using BookingApp.Server.Data;
using BookingApp.Shared;
using BookingApp.Shared.Requests.AuthenticationRequests;
using BookingApp.Shared.Responses.AuthenticationResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Server.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthenticationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AuthenticationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("login")]
        public async Task<IActionResult> LoginCustomer([FromBody] BookingAppLoginRequest loginRequest)
        {
            if (loginRequest == null)
                return BadRequest("Request is null");

            try
            {
                if (loginRequest.AccountType == "Customer")
                {
                    var dbCustomer = _context.Customers.FirstOrDefault(c => c.Password == loginRequest.Password && c.Email == loginRequest.Email);
                    if (dbCustomer == null)
                    {
                        return Ok(new BookingAppLoginResponse
                        {
                            Success = false,
                            Message = "Invalid email or password"
                        });
                    }

                    return Ok(new BookingAppLoginResponse
                    {
                        Success = true,
                        Message = "Login successful",
                        Customer = dbCustomer
                    });
                }
                else if (loginRequest.AccountType == "Business")
                {
                    var dbBusiness = _context.Businesses.FirstOrDefault(b => b.BizPass == loginRequest.Password && b.BizEmail == loginRequest.Email);
                    if (dbBusiness == null)
                    {
                        return Ok(new BookingAppLoginResponse
                        {
                            Success = false,
                            Message = "Invalid email or password"
                        });
                    }

                    return Ok(new BookingAppLoginResponse
                    {
                        Success = true,
                        Message = "Login successful",
                        Business = dbBusiness
                    });
                }

                return BadRequest(new BookingAppLoginResponse
                {
                    Success = false,
                    Message = "Invalid account type"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new BookingAppLoginResponse
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }


        [HttpPost("loginbusiness")]
        public async Task<IActionResult> LoginBusiness(string email, string pass)
        {
            var dbBusiness = _context.Businesses.FirstOrDefault(b => b.BizPass == pass && b.BizEmail == email);

            if (dbBusiness == null)
                return (Ok("Invalid email or password"));
            else
                return Ok("Login");
        }

        [HttpPost]
        public async Task<IActionResult> Register()
        {
            return Ok("Register");
        }
    }
}
