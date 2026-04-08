using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECom.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ECom.Infrastructure.Data
{
//    What Infrastructure Contains

//Infrastructure is the “HOW” layer.

//Typical content:

//EF Core DbContext

//Repository implementations

//External services(Email, SMS, File Storage)

//Third-party APIs

//Caching(Redis)

//Logging providers
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }

        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        // Configure the database connection string here if not configured externally
        //        optionsBuilder.UseSqlServer("YourConnectionStringHere");
        //    }
        //}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category configuration
            modelBuilder.Entity<Category>(entity =>
            {
                //entity.HasKey(e => e.Id);
               // entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                //entity.Property(e => e.Description).HasMaxLength(500);
                //entity.Property(e => e.CreatedAt).IsRequired();
            });

            // Product configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.Price).HasColumnType("decimal(18,2)").IsRequired();
                //entity.Property(e => e.Stock).IsRequired();
                //entity.Property(e => e.ImageUrl).HasMaxLength(500);
               // entity.Property(e => e.CreatedAt).IsRequired();

               /* entity.HasOne(e => e.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(e => e.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);*/
            });

            // Customer configuration
          
        }
    }
}
