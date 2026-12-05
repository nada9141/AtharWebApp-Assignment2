using AtharWebApp.Data;
using AtharWebApp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtharWebApp.Controllers
{
    public class OpportunitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OpportunitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Reads the signed-in volunteer's id from the session (null = not signed in)
        private int? CurrentVolunteerId()
        {
            return HttpContext.Session.GetInt32("VolunteerId");
        }

        // Sends a visitor who is not signed in to the Sign in page
        private IActionResult GoToLogin(string? returnUrl)
        {
            TempData["Error"] = "Please sign in first.";
            return RedirectToAction("Login", "Account", new { returnUrl = returnUrl });
        }

        // ============ RETRIEVE ============

        // GET: Opportunities
        public async Task<IActionResult> Index()
        {
            return View(await _context.Opportunities.OrderBy(o => o.Date).ToListAsync());
        }

        // GET: Opportunities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var opportunity = await _context.Opportunities
                .Include(o => o.Registrations)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (opportunity == null)
            {
                return NotFound();
            }

            int? volunteerId = CurrentVolunteerId();
            ViewBag.AlreadyRegistered = volunteerId != null &&
                opportunity.Registrations.Any(r => r.VolunteerId == volunteerId);

            return View(opportunity);
        }

        // ============ SEARCH ============

        // GET: Opportunities/SearchForm
        public IActionResult SearchForm()
        {
            // Session: fill the box with the last word this user searched for
            ViewBag.LastSearch = HttpContext.Session.GetString("LastSearch");
            return View();
        }

        // POST: Opportunities/ShowSearchFormResult
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShowSearchFormResult(string? SearchText, string? City)
        {
            SearchText = (SearchText ?? string.Empty).Trim();

            // Session: remember the search for the rest of the visit
            if (SearchText != string.Empty)
            {
                HttpContext.Session.SetString("LastSearch", SearchText);
            }

            var query = _context.Opportunities.AsQueryable();

            if (SearchText != string.Empty)
            {
                query = query.Where(o => o.Title.Contains(SearchText)
                                      || o.Organization.Contains(SearchText)
                                      || (o.Description != null && o.Description.Contains(SearchText)));
            }

            if (!string.IsNullOrEmpty(City) && City != "All")
            {
                query = query.Where(o => o.City == City);
            }

            ViewBag.SearchText = SearchText;
            ViewBag.SearchCity = string.IsNullOrEmpty(City) ? "All" : City;

            // Show the results with the same Index view
            return View("Index", await query.OrderBy(o => o.Date).ToListAsync());
        }

        // ============ CREATE ============

        // GET: Opportunities/Create
        public IActionResult Create()
        {
            if (CurrentVolunteerId() == null)
            {
                return GoToLogin(Url.Action(nameof(Create)));
            }
            return View(new Opportunity { Date = DateTime.Today.AddDays(7), Hours = 2, Seats = 5 });
        }

        // POST: Opportunities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,Organization,City,Date,Hours,Seats,Description")] Opportunity opportunity)
        {
            if (CurrentVolunteerId() == null)
            {
                return GoToLogin(Url.Action(nameof(Create)));
            }

            if (ModelState.IsValid)
            {
                _context.Add(opportunity);
                await _context.SaveChangesAsync();
                TempData["Message"] = "The opportunity \"" + opportunity.Title + "\" has been added.";
                return RedirectToAction(nameof(Index));
            }
            return View(opportunity);
        }

        // ============ UPDATE ============

        // GET: Opportunities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (CurrentVolunteerId() == null)
            {
                return GoToLogin(Url.Action(nameof(Edit), new { id = id }));
            }
            if (id == null)
            {
                return NotFound();
            }

            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null)
            {
                return NotFound();
            }
            return View(opportunity);
        }

        // POST: Opportunities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Organization,City,Date,Hours,Seats,Description")] Opportunity opportunity)
        {
            if (CurrentVolunteerId() == null)
            {
                return GoToLogin(Url.Action(nameof(Edit), new { id = id }));
            }
            if (id != opportunity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(opportunity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Opportunities.Any(e => e.Id == opportunity.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }
                TempData["Message"] = "The opportunity has been updated.";
                return RedirectToAction(nameof(Index));
            }
            return View(opportunity);
        }

        // ============ DELETE ============

        // GET: Opportunities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (CurrentVolunteerId() == null)
            {
                return GoToLogin(Url.Action(nameof(Delete), new { id = id }));
            }
            if (id == null)
            {
                return NotFound();
            }

            var opportunity = await _context.Opportunities
                .FirstOrDefaultAsync(m => m.Id == id);
            if (opportunity == null)
            {
                return NotFound();
            }
            return View(opportunity);
        }

        // POST: Opportunities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (CurrentVolunteerId() == null)
            {
                return GoToLogin(Url.Action(nameof(Index)));
            }

            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity != null)
            {
                _context.Opportunities.Remove(opportunity); // its registrations are deleted too
                await _context.SaveChangesAsync();
                TempData["Message"] = "The opportunity has been deleted.";
            }
            return RedirectToAction(nameof(Index));
        }

        // ============ SIGN UP FOR AN OPPORTUNITY ============

        // POST: Opportunities/Register/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(int id)
        {
            int? volunteerId = CurrentVolunteerId();
            if (volunteerId == null)
            {
                return GoToLogin(Url.Action("Index", "Home") + "#opportunities");
            }

            var opportunity = await _context.Opportunities.FindAsync(id);
            if (opportunity == null)
            {
                return NotFound();
            }

            bool alreadyRegistered = await _context.Registrations
                .AnyAsync(r => r.VolunteerId == volunteerId && r.OpportunityId == id);

            if (alreadyRegistered)
            {
                TempData["Error"] = "You are already signed up for: " + opportunity.Title;
            }
            else if (opportunity.Seats <= 0)
            {
                TempData["Error"] = "Sorry, this opportunity is full.";
            }
            else
            {
                opportunity.Seats--; // one seat fewer
                _context.Registrations.Add(new Registration
                {
                    VolunteerId = volunteerId.Value,
                    OpportunityId = id,
                    RegisteredAt = DateTime.Now
                });
                await _context.SaveChangesAsync();
                TempData["Message"] = "You are signed up for: " + opportunity.Title;
            }

            return Redirect(Url.Action("Index", "Home") + "#opportunities");
        }

        // POST: Opportunities/CancelRegistration/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelRegistration(int id)
        {
            int? volunteerId = CurrentVolunteerId();
            if (volunteerId == null)
            {
                return GoToLogin(Url.Action("Profile", "Account"));
            }

            var registration = await _context.Registrations
                .Include(r => r.Opportunity)
                .FirstOrDefaultAsync(r => r.VolunteerId == volunteerId && r.OpportunityId == id);

            if (registration != null)
            {
                if (registration.Opportunity != null)
                {
                    registration.Opportunity.Seats++; // give the seat back
                }
                _context.Registrations.Remove(registration);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Your sign-up has been cancelled.";
            }

            return RedirectToAction("Profile", "Account");
        }
    }
}
