using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using BookingApp.Shared;
using BookingApp.Server.Data;
using BookingApp.Shared.Requests.BusinessRequests;
using BookingApp.Shared.Responses.BusinessResponse;
using Microsoft.EntityFrameworkCore;
using BookingApp.Shared.Requests.CustomerRequests;
using BookingApp.Shared.Responses.CustomerResponse;

namespace BookingApp.Server.Controllers
{
    [Route("api/customer")]
    [ApiController]
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCustomer(Customer customer)
        {
            if (customer == null)
                return BadRequest("Customer data is invalid.");

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return Ok(customer);
        }

        [HttpPost("getcustomerbyID")]
        public async Task<IActionResult> Get(GetCustomerByIdRequest request)
        {
            var customer = _context.Customers
                //.Include(s => s.services)
                .FirstOrDefault(q => q.CustomerID == request.CustomerId);
            //The Server Oject-The Table- The first value that matches the condition - Comparing the ID value

            return Ok(new GetCustomerByIdResponse
            {
                Success = true,
                Message = "Login successful",
                Customer = customer
            });
        }
    }
}
