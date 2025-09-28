using AutoMapper;
using Domain.Exceptions;
using Domain.Models.IDentityModuLes;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using ServicesAbstractions;
using Shared.DataTransfareObjects.IDintityDTOs;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class AuthenticationService (UserManager<ApplicationUser> _userManager ,IConfiguration _configuration ,IMapper _mapper): IAuthenticationService
    {
        //1
        public async Task<bool> CheakeEmailAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            return user is not null;

        }

        //3
        public async Task<AddressDto> GetCurrentUserAddress(string email)
        {
            var user = _userManager.Users.Include(u => u.Address)
                .FirstOrDefault(u => u.Email == email) ?? throw new UserNotFoundException(email);
            if (user.Address is not null)
                return _mapper.Map<Address, AddressDto>(user.Address);
            else
                throw new AddressNotFoundException(user.DisplayName);
        }
        //2
        public async Task<UserDto> GetCurrentUserAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email) ?? throw new UserNotFoundException(email);
            return new UserDto()
            {
                DisplayName =  user.DisplayName,
                Email = user.Email,
                Token =await CreateTokenAsync(user) 
            };
        }

        public async Task<UserDto> LoginAsync(LoginDto loginDto)
        {
           //check if email Exist
           var user =await _userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)  throw new UserNotFoundException(loginDto.Email);

           //chech password
           var IsPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
            //return UserDto
            if (IsPasswordValid)
            {
                return new UserDto()
                {
                    DisplayName = user.DisplayName,
                    Email = user.Email,
                    Token =await CreateTokenAsync(user)
                };
            }
            else
                throw new UnauthorizedException();
        }



        public async Task<UserDto> RegisterAsync(RegisterDto registerDto)
        {
            //Mapping RegisterDto to Application User
            var user = new ApplicationUser()
            {
                DisplayName = registerDto.DisplayName,
                Email = registerDto.Email,
                PhoneNumber = registerDto.phoneNumber,
                UserName = registerDto.UserName

            };
            //Create User [Application User]
            var result = await _userManager.CreateAsync(user, registerDto.Password);
            if (result.Succeeded)
            {
                return new UserDto()
                {
                    //Return User Dto 
                    DisplayName = registerDto.DisplayName,
                    Email = registerDto.Email,
                    Token =await CreateTokenAsync(user )
                };
            }
            else
            {
                //throw Exceptiom Bad Request
                var errors = result.Errors.Select(E => E.Description).ToList();
                throw new BadRequestException(errors);
            }

        }
        //4
        public async Task<AddressDto> UpdateCurrentUserAddress(string email, AddressDto addressDto)
        {
            var user = _userManager.Users.Include(u => u.Address)
                .FirstOrDefault(u => u.Email == email) ?? throw new UserNotFoundException(email);
            if(user.Address is not null) //Update Address
            {
                user.Address.FirstName = addressDto.FirstName;
                user.Address.LastName = addressDto.LastName;
                user.Address.City = addressDto.City;
                user.Address.Country = addressDto.Country;
                user.Address.Street = addressDto.Street;
            }
            else //Add Adress 
            {
                user.Address = _mapper.Map<AddressDto, Address>(addressDto);
            }
           await _userManager.UpdateAsync(user);
            return _mapper.Map<AddressDto>(user.Address);
        }

        private async Task<string> CreateTokenAsync(ApplicationUser user )
        {
            var Claims = new List<Claim>()
            {
                new (ClaimTypes.Email ,user.Email!),
                new (ClaimTypes.Name , user.UserName!),
                new (ClaimTypes.NameIdentifier ,user.Id!)
            };
            var Roles = await _userManager.GetRolesAsync(user);
            foreach(var role in Roles)
            {
                Claims.Add(new Claim(ClaimTypes.Role, role)); 
            }
            var secritKey = _configuration.GetSection("JWTOptions")["SecretKey"];
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secritKey));
            var credintials = new SigningCredentials(key ,SecurityAlgorithms.HmacSha256);
            var Token = new JwtSecurityToken(
                issuer: _configuration["JWTOptions:Issure"],
                audience: _configuration["JWTOptions:Audience"],
                claims: Claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: credintials);
            return new JwtSecurityTokenHandler().WriteToken(Token);
                
        }

    }
}
