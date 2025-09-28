using Shared.DataTransfareObjects.IDintityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServicesAbstractions
{
    public interface IAuthenticationService
    {
        //Login
        //Take Email and PassWord then ReturnToken , Email  and displayname
        Task<UserDto> LoginAsync(LoginDto loginDto);


        //Register
        //Take Email ,password ,userName ,DisplayName And phoneNumber
        //then Return Token ,Email and Display Name
        Task<UserDto> RegisterAsync(RegisterDto registerDto);

        //Check Email
        //TAke Email then Return biilran To Client
        Task<bool> CheakeEmailAsync(string email);

        //Get Current User Adress
        //Take Email then Return Adress of Current Logged in User
        Task<AddressDto> GetCurrentUserAddress(string email);
        //Update Current User Adress
        //Take Updated Address And Email then Return Adress after Update 
        Task<AddressDto> UpdateCurrentUserAddress(string email  , AddressDto addressDto);

        //get Current User
        //Take Email then Return Token Email and display Name To Client
        Task<UserDto> GetCurrentUserAsync(string email);
    }
}
