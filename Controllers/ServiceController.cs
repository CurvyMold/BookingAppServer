using BookingApp.Server.Data;
using BookingApp.Shared.Requests.BusinessRequests;
using BookingApp.Shared.Responses.BusinessResponse;
using BookingApp.Shared;
using Microsoft.AspNetCore.Mvc;
using BookingApp.Shared.Requests.ServiceRequests;
using BookingApp.Shared.Responses.ServiceResponse;
using ZstdSharp.Unsafe;

namespace BookingApp.Server.Controllers
{
    [Route("api/Service")]
    [ApiController]
    public class ServiceController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ServiceController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateService(Service service)
        {

            
            if (service == null)
                return BadRequest("Service data is invalid.");

            try
            {
                _context.Services.Add(service);
                await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                Console.WriteLine(  ex.Message);
            }
            return Ok(service);
        }

        [HttpPost("getservicebyid")]
        public async Task<IActionResult> Get(GetServiceFromServiceIDRequest request)
        {
            var service = _context.Services
                .FirstOrDefault(s => s.ServiceID == request.ServiceId);
            //The Server Oject-The Table- The first value that matches the condition - Comparing the ID value

            return Ok(new GetServiceFromServiceIDResponse
            {
                Success = true,
                Message = "Service Retrieved",
                Service = service
            });
        }

        [HttpPost("deleteservicebyid")]
        public async Task<IActionResult> Post(DeleteServiceByIdRequest request)
        {
            var service = _context.Services
                .FirstOrDefault(s => s.ServiceID == request.ServiceId);
            try
            {
                _context.Remove(service);
                _context.SaveChanges();
                return Ok();
            }
            catch(Exception ex)
            {
                return BadRequest();
            }
        }

        [HttpPost("updateservice")]
        public async Task<IActionResult> Post(Service service)
        {

            try
            {
                _context.Update(service);
                _context.SaveChanges();

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest();
            }
        }
    }
}
