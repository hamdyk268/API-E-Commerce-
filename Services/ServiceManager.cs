using AutoMapper;
using Domain.Contracts;
using Domain.Models.IDentityModuLes;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using ServicesAbstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class ServiceManager(IUnitOfWork _unitOfWork , IMapper _mapper,IBasketRepository basketRepository ,UserManager<ApplicationUser> _userManager ,IConfiguration _configuration) : IServiceManager
    {
        private readonly Lazy<IproductService> _LazyProductServic = new Lazy<IproductService> (() => new ProductService(_unitOfWork, _mapper));
        public IproductService productService => _LazyProductServic.Value;

        private readonly Lazy<IBasketService>_LazyBasketService=new Lazy<IBasketService> (()=> new BasketService(basketRepository,_mapper));
        public IBasketService BasketService => _LazyBasketService.Value;

        private readonly Lazy<IAuthenticationService> _LazyAuthenticationService = new Lazy<IAuthenticationService>(() => new AuthenticationService(_userManager ,_configuration,_mapper));

        public IAuthenticationService AuthenticationService => _LazyAuthenticationService.Value;
    }
}
