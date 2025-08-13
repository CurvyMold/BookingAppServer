using BookingApp.Server.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookingApp.Server.Controllers
{
    public class SearchControllor : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        private readonly ApplicationDbContext _context;

        public SearchControllor(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("search/{query}")]
        public async Task<IActionResult> SearchBusinesses(string query)
        {
            var businesses = await _context.Businesses
                .Where(b => b.BizName.Contains(query) || query.Length >= 3 && b.BizName.StartsWith(query))
                .ToListAsync();

            return Ok(businesses);
        }
    }
}
