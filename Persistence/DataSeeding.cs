using Domain.Contracts;
using Domain.Models.IDentityModuLes;
using Domain.Models.OrdeRModules;
using Domain.Models.ProductsModules;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Persistence.Data;
using Persistence.IDentitieS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistence
{
    public class DataSeeding(StoreDbContext _dbContext,UserManager<ApplicationUser> _userManager, 
        RoleManager<IdentityRole> _roleManager,StoreIdentityDbcontext _identityDbcontext ) : IDataSeeding
    {
       //محتاجه اخلي clr create object from data seeding
        
        public void Dataseed()
        {
            try
            {
                if (_dbContext.Database.GetPendingMigrations().Any())
                {
                    _dbContext.Database.Migrate();
                    // cheack if you found any migration  applayed it 
                }
                if (!_dbContext.productBrands.Any())
                {
                    var ProductBrandData = File.ReadAllText(@"..\Persistence\\Data\\DataSeeds\\brands.json");
                    var ProductBrands = JsonSerializer.Deserialize<List<productBrand>>(ProductBrandData);
                    if (ProductBrands != null && ProductBrands.Any())
                    {
                        _dbContext.productBrands.AddRange(ProductBrands);
                    }
                    //var ProductBrandData = File.ReadAllText("D:\\taskat الدوره\\API\\E-Commerce\\Persistence\\Data\\DataSeeds\\brands.json");
                    //دا كدا مش مظبوط لاانه هيتغير من سيرفر للتاني 

                }
                if (!_dbContext.ProductTypes.Any())
                {
                    var ProductTypeData = File.ReadAllText(@"..\Persistence\Data\DataSeeds\types.json");
                    var ProductTypes = JsonSerializer.Deserialize<List<ProductType>>(ProductTypeData);
                    if (ProductTypes != null && ProductTypes.Any())
                    {
                        _dbContext.ProductTypes.AddRange(ProductTypes);
                    }
                    //var ProductBrandData = File.ReadAllText("D:\\taskat الدوره\\API\\E-Commerce\\Persistence\\Data\\DataSeeds\\brands.json");
                    //دا كدا مش مظبوط لاانه هيتغير من سيرفر للتاني 

                }
                if (!_dbContext.Products.Any())
                {
                    var productData = File.ReadAllText(@"..\Persistence\Data\DataSeeds\products.json");//هنا بقراfileها من 
                    var products = JsonSerializer.Deserialize<List<Product>>(productData);
                    if (products != null && products.Any())
                    {
                        _dbContext.Products.AddRange(products);
                    }
                }
                if (!_dbContext.Set<DeliveryMethod>().Any())
                {
                    var DeliveryMethodData = File.ReadAllText(@"..\Persistence\Data\DataSeeds\delivery.json");//هنا بقراfileها من 
                    var DeliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(DeliveryMethodData);
                    if (DeliveryMethods != null && DeliveryMethods.Any())
                    {
                        _dbContext.Set<DeliveryMethod>().AddRange(DeliveryMethods);
                    }
                }
                _dbContext.SaveChanges();

            }
            catch(Exception ex)
            {

            }
        }

        public async void IdentityDataSeed()
        {
            if( !_roleManager.Roles.Any())
            {
               await _roleManager.CreateAsync(new IdentityRole("Admin"));
               await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));

            }
            if (!_userManager.Users.Any())
            {
                try
                {
                    var user1 = new ApplicationUser()
                    {
                        Email = "Mohamed@gmail.com",
                        DisplayName = "Mohamed Ahmed",
                        PhoneNumber = "01004801272",
                        UserName = "MohamedAhmed"
                    };
                    var user2 = new ApplicationUser()
                    {
                        Email = "Salma@gmail.com",
                        DisplayName = "Salma Ahmed",
                        PhoneNumber = "01004801272",
                        UserName = "SalmaAhmed"
                    };
                    await _userManager.CreateAsync(user1, "P@$$w0rd");
                    await _userManager.CreateAsync(user2, "P@$$w0rd");

                    await _userManager.AddToRoleAsync(user1, "Admin");
                    await _userManager.AddToRoleAsync(user1, "SuperAdmin");
                   await _identityDbcontext.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    throw ex;
                }


            }
        }
    }
}
