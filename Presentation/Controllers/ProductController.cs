using System.Text.Json;
using System.Threading.Tasks;
using Application.Service;
using ECom.Application.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Presentation.ViewModels;

namespace Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;
        private readonly IMemoryCache _memoryCache;
        private readonly IDistributedCache _distributedCache;

        public ProductController(ProductService productService,IMemoryCache memoryCache,IDistributedCache distributedCache)
        {
            _productService = productService;
            _memoryCache = memoryCache;
            _distributedCache = distributedCache;
        }

        [HttpPost("AddMemCached")]

        public IActionResult testCach(string key, string value)
        {
            _memoryCache.Set(key, value);
            return Ok("Cached");
        }

        [HttpGet("getCached")]
      
        public IActionResult getCach(string key)
        {
            //var value = _memoryCache.Get<string>(key);
            //if (value == null)
            //{
            //    return NotFound("Key not found in cache");
            //}
            //return Ok(value);
            if (_memoryCache.TryGetValue(key, out string value))
            {
                return Ok(value);
            }
            else
            {
                return NotFound("Key not found in cache");
            }
        }
       

        [HttpGet]
        public IActionResult GetAll()
        {
            var products = _productService.GetAllProducts();
            var productViewModels = products.Select(p => new ProductViewModel
            {
               
                Name = p.Name,
                Price = p.Price,
                Description = p.Description
            }).ToList();
            return Ok(productViewModels);
        }

        [HttpPost]
        public IActionResult Add(ProductViewModel productViewModel)
        {
            var productDto = new ProductDto
            {
                Name = productViewModel.Name,
                Price = productViewModel.Price,
                Description = productViewModel.Description
            };
            _productService.AddProduct(productDto);
            return Ok("Product Is Added");
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            string recordKey= $"Product_{id}";
            // try to get data from redis 
            var cachedProduct=await _distributedCache.GetStringAsync(recordKey);
            if (!string.IsNullOrEmpty(cachedProduct))
            {
                // if found in cache return it
                var productViewModelCached = JsonSerializer.Deserialize<ProductViewModel>(cachedProduct);
                return Ok(productViewModelCached);
            }
            var productDto = _productService.GetProductById(id);
            if (productDto == null)
            {
                return NotFound();
            }
            var productViewModel = new ProductViewModel
            {
                Name = productDto.Name,
                Price = productDto.Price,
                Description = productDto.Description
            };

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10),
                SlidingExpiration = TimeSpan.FromMinutes(2)
            };
            var jsonData = JsonSerializer.Serialize(productViewModel);
            await _distributedCache.SetStringAsync(recordKey, jsonData, options);
            return Ok(productViewModel);
        }

        [HttpPut]
        [Route("{id}")]
        public IActionResult Update(int id, ProductViewModel productViewModel)
        {
            var existingProduct = _productService.GetProductById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            var productDto = new ProductDto
            {
                Id = id,
                Name = productViewModel.Name,
                Price = productViewModel.Price,
                Description = productViewModel.Description
            };
            _productService.UpdateProduct(productDto);
            return Ok("Product updated successfully");
        }

        [HttpDelete]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            var existingProduct = _productService.GetProductById(id);
            if (existingProduct == null)
            {
                return NotFound();
            }

            _productService.DeleteProduct(id);
            return Ok("Product deleted successfully");
        }

    }
}
