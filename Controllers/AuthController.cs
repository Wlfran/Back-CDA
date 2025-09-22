using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReparacionVehiculos.JWT;
using ReparacionVehiculos.Models;
using ReparacionVehiculos.Models.DTOs.Request;
using ReparacionVehiculos.Services;
using ReparacionVehiculos.Services.Interfaces;
using ReparacionVehiculos.Utilities;
using System;
using System.Security.Cryptography;
using System.Text;

namespace ReparacionVehiculos.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] Login request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                return Ok(ApiResponse<object>.SuccessResponse(response, "Login exitoso"));
            }
            catch (Exception ex)
            {
                return BadRequest(ApiResponse<string>.FailureResponse(ex.Message));
            }
        }


    }

}

