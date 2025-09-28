using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServicesAbstractions;
using Shared.DataTransfareObjects.IDintityDTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace presentation.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class AuthenticationController(IServiceManager _serviceManager):ControllerBase
    {
        //Endpoint Get Login
       // [Authorize]
        [HttpPost("Login")] //Post BaseUrl/api/Authentication/Login
        
        public async Task<ActionResult<UserDto>> Login(LoginDto loginDto)
        {
            var user =await _serviceManager.AuthenticationService.LoginAsync(loginDto);
            return Ok(user);
        }
        //regester
        [HttpPost("Register")] //Post BaseUrl/api/Authentication/Login
        public async Task<ActionResult<UserDto>> Register(RegisterDto registerDto)
        {
            var user=await _serviceManager.AuthenticationService.RegisterAsync(registerDto);
            return Ok(user);
        }

        //check email
       // [Authorize]
        [HttpGet("CheckEmail")] //Get BaseUrl/api/Authentivation/CheckEmail
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var Result =await _serviceManager.AuthenticationService.CheakeEmailAsync(email);
            return Ok(Result);
        }

        //Get Current User
        [HttpGet("CurrentUser")]
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var user =await _serviceManager.AuthenticationService.GetCurrentUserAsync(email);
            return Ok(user);
        }

        //Get Current User Address
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var address = await _serviceManager.AuthenticationService.GetCurrentUserAddress(email);
            return Ok(address);
        }
        //Update current User Address
        [HttpPut("Address")]//putBaseURl/api /aythentication/address
        public async Task<ActionResult<AddressDto>>UpdateCurrentUserAddress(AddressDto addressDto)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var UpdateAddress= await _serviceManager.AuthenticationService.UpdateCurrentUserAddress(email, addressDto);
            return Ok(UpdateAddress);
        }

    }
}
