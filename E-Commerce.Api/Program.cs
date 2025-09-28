
using Domain.Contracts;
using Domain.Models.IDentityModuLes;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Persistence;
using Persistence.Data;
using Persistence.IDentitieS;
using Persistence.Reposotries;
using Services;
using Services.MappingProfiles;
using ServicesAbstractions;
using Shared.ErrorModels;

namespace E_Commerce.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
          
            #region DI
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddSwaggerServices();//

            builder.Services.AddInfrastructureServices(builder.Configuration);//
            builder.Services.AddApplicationServices();  //
           // builder.Services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<StoreIdentityDbcontext>();

            builder.Services.AddWepApplicationService();//
            builder.Services.AddJWTService(builder.Configuration);
            builder.Services.AddAuthorization();
            #endregion

            var app = builder.Build();

           using var scope = app.Services.CreateScope();//??? ???? Scope
            
            var objectOfDataSeeding = scope.ServiceProvider.GetRequiredService<IDataSeeding>();//???? ?? servic ineed to create object
            objectOfDataSeeding.Dataseed();
            objectOfDataSeeding.IdentityDataSeed();


            app.UseMiddleware<CustomExceptionHandlerMiddleWare>();

            //app.Use(async (RequestContext, NextMiddleware) =>
            //{
            //    Console.WriteLine("Request Under processing");
            //    await NextMiddleware.Invoke();
            //    Console.WriteLine("Waiting Response ");
            //    Console.WriteLine(RequestContext.Response.Body);
            //});

            // Configure the HTTP request pipeline.
            #region MiddleWare
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseAuthentication();

            app.UseAuthorization();


            app.MapControllers();
            #endregion

            app.Run();
        }
    }
}
