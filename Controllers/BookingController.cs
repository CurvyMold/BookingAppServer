using BookingApp.Server.Data;
using BookingApp.Shared;
using BookingApp.Shared.DTOs;
using BookingApp.Shared.Requests.BookingRequests;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Server.Controllers
{
    [ApiController]
    [Route("api/BookingController")]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] Booking booking)
        {
            if (booking == null || booking.CustomerID == Guid.Empty || booking.ServiceID == Guid.Empty)
            {
                return BadRequest("Invalid booking data.");
            }

            booking.BookingID = Guid.NewGuid(); // Ensure ID is set server-side so that it cant be pinched by attackers
            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Booking created successfully", booking.BookingID });
        }

        [HttpPost("businessBooking")]
        public async Task<IActionResult> GetBookingsForBusiness(BookingRequest bookingRequest)
        {
            var bookingDTOs = await _context.Bookings
             .Include(b => b.Customer)
             .Include(b => b.Service)
             .Where(b => b.Service.BusinessID == bookingRequest.BusinessID)
             .Select(b => new BookingDTO
             {
                 Id = b.BookingID,
                 DatetimeBooking = b.DatetimeBooking,
                 CustomerName = b.Customer.Name,
                 ServiceName = b.Service.ServiceName
             })
            .ToListAsync();

            return Ok(bookingDTOs);
        }

        [HttpPost("customerAppointments")]
        public async Task<IActionResult> GetBookingsForCustomer([FromBody] Guid customerId)
        {
            var result = await _context.Bookings
                .Where(b => b.CustomerID == customerId)
                .Include(b => b.Service)// Include Business here
                .Select(b => new CustomerBookingDTO
                {
                    ServiceName = b.Service.ServiceName,     
                    BusinessName = b.businessName,
                    Date = b.DatetimeBooking
                })
                .ToListAsync();

            return Ok(result);
        }


    }
}
