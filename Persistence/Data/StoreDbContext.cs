using Domain.Models.ProductsModules;
using Microsoft.EntityFrameworkCore;
using Persistence.Data.Configurations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Persistence.Data
{
    public class StoreDbContext(DbContextOptions<StoreDbContext> options):DbContext(options)
    {
        
        public DbSet<Product> Products { get; set; }
        public DbSet<productBrand> productBrands { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // modelBuilder.ApplyConfiguration(new ProductConfiguration());   دي طريقه في طريقه اسهل 
           // modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); 
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly); //هنا لو موجود ف project تاني علشان كدا عملت class for asemblyRefrance
                                                                                              
        }
        
    }
}
