using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.IRepositories;
using ECom.Application.Dtos;
using ECom.Domain.Entities;


namespace Application.Service
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
           _productRepository = productRepository;
        }

        public void AddProduct(ProductDto product)
        {
            var productEntity = new Product
            {
                Name = product.Name,
                Price = product.Price,
                Description = product.Description
            };
            _productRepository.Add(productEntity);
        }

        public IEnumerable<ProductDto> GetAllProducts()
        {
            var products = _productRepository.GetAll();
            var productDtos = products.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Description = p.Description
            }).ToList();

            return productDtos;
        }

        public ProductDto GetProductById(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null) return null;
            
            var productDto = new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description
            };
            
            return productDto;
        }

        public void UpdateProduct(ProductDto product)
        {
            var productEntity = new Product
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Description = product.Description
            };
            _productRepository.Update(productEntity);
        }

        public void DeleteProduct(int id)
        {
            _productRepository.Delete(id);
        }
    }
}
