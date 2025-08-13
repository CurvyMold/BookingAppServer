using BookingApp.Server.Data;
using BookingApp.Shared;
using BookingApp.Shared.Requests.BusinessRequests;
using BookingApp.Shared.Responses.AuthenticationResponse;
using BookingApp.Shared.Responses.BusinessResponse;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZstdSharp.Unsafe;

namespace BookingApp.Server.Controllers
{
    [Route("api/Business")]
    [ApiController]
    public class BusinessController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusinessController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> CreateBusiness(Business business)
        {
            if (business == null)
                return BadRequest("Business data is invalid.");

            _context.Businesses.Add(business);
            await _context.SaveChangesAsync();
            return Ok(business);
        }

        [HttpPost("getbusinessbyid")]
        public async Task<IActionResult> Get(GetBusinessByIdRequest request)
        {


            var business =  _context.Businesses
                .Include(s => s.services)
                .Include(s => s.BusinessOpenTimes)
                .FirstOrDefault( q => q.BusinessID == request.BusinessId);
            
            foreach (var openTime in business.BusinessOpenTimes)
            {
                openTime.Business = null;
            }

            return Ok(new GetBusinessByIdResponse
            {
                Success = true,
                Message = "Login successful",
                Business = business
            });
        }



        [HttpPost("uploadbusinesshours")]
        public async Task<IActionResult> UploadBusinessHours(UploadBusinessHoursRequest request)
        {

            try
            {

                foreach(var obj in request.BusinessOpenTimes)
                {
                    obj.Business = null;
                }


                _context.BusinessOpenTimes.AddRange(request.BusinessOpenTimes);

                await _context.SaveChangesAsync();

            }
            catch(Exception ex)
            {
                Console.WriteLine(  ex.Message);
            }
            return Ok(new UploadBusinessHoursResponse());
        }

        [HttpPost("updatebusinesshours")]
        public async Task<IActionResult> UpdateBusinessHours(UpdateBusinessHoursRequest request)
        {

            try
            {

                foreach (var obj in request.BusinessOpenTimes)
                {
                    obj.Business = null;
                }


                _context.BusinessOpenTimes.UpdateRange(request.BusinessOpenTimes);

                await _context.SaveChangesAsync();

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            return Ok(new UpdateBusinessHoursResponse());
        }

        [HttpPost("getallbusinesses")]
        public async Task<IActionResult> Post()
        {
            var businesses = _context.Businesses.ToList();
       
            return Ok(new GetAllBusinessesResponse
            {
                Businesses = businesses
            });
        }

    }
}
