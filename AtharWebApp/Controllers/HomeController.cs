using System.Diagnostics;
using AtharWebApp.Data;
using AtharWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtharWebApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: / or /Home/Index
        public async Task<IActionResult> Index()
        {
            // ----- Cookies: count the visits and remember the last visit -----
            int visitCount = 0;
            int.TryParse(Request.Cookies["VisitCount"], out visitCount);
            visitCount++;

            ViewBag.VisitCount = visitCount;
            ViewBag.LastVisit = Request.Cookies["LastVisit"]; // null on the first visit

            SetCookie("VisitCount", visitCount.ToString(), 365);
            SetCookie("LastVisit", DateTime.Now.ToString("yyyy-MM-dd HH:mm"), 365);

            // ----- Database: read all opportunities, nearest date first -----
            var opportunities = await _context.Opportunities
                .OrderBy(o => o.Date)
                .ToListAsync();

            // ----- Session: if a volunteer is signed in, read their hours and sign-ups -----
            int? volunteerId = HttpContext.Session.GetInt32("VolunteerId");
            if (volunteerId != null)
            {
                ViewBag.TotalHours = await _context.Registrations
                    .Where(r => r.VolunteerId == volunteerId)
                    .SumAsync(r => r.Opportunity!.Hours);

                ViewBag.MyOpportunityIds = await _context.Registrations
                    .Where(r => r.VolunteerId == volunteerId)
                    .Select(r => r.OpportunityId)
                    .ToListAsync();
            }

            return View(opportunities);
        }

        // GET: /Home/About
        public IActionResult About()
        {
            return View();
        }

        // POST: /Home/SetTheme  (saves the chosen theme in a cookie for 30 days)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SetTheme(string theme, string? returnUrl)
        {
            if (theme != "dark")
            {
                theme = "light";
            }

            SetCookie("Theme", theme, 30);

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction(nameof(Index));
        }

        // Helper used by the actions above to create a cookie
        private void SetCookie(string cookieName, string cookieValue, int days)
        {
            CookieOptions options = new CookieOptions
            {
                Expires = DateTime.Now.AddDays(days), // how long the browser keeps the cookie
                HttpOnly = true,                      // JavaScript cannot read it
                Secure = true,                        // sent over HTTPS only
                SameSite = SameSiteMode.Strict        // not sent with requests from other sites
            };
            Response.Cookies.Append(cookieName, cookieValue, options);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
