using AtharWebApp.Data;
using AtharWebApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AtharWebApp.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Built-in ASP.NET Core class that hashes and checks passwords
        private readonly PasswordHasher<Volunteer> _hasher = new PasswordHasher<Volunteer>();

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ============ SIGN UP (Create) ============

        // GET: /Account/Signup
        public IActionResult Signup()
        {
            if (HttpContext.Session.GetInt32("VolunteerId") != null)
            {
                return RedirectToAction(nameof(Profile));
            }
            return View(new SignupViewModel());
        }

        // POST: /Account/Signup  (receives the New account form)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Signup(SignupViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model); // show the form again with the error messages
            }

            string email = model.Email.Trim().ToLower();

            // Search the database: is this email already used?
            bool emailUsed = await _context.Volunteers.AnyAsync(v => v.Email == email);
            if (emailUsed)
            {
                ModelState.AddModelError(nameof(model.Email), "An account with this email already exists.");
                return View(model);
            }

            var volunteer = new Volunteer
            {
                FullName = model.FullName.Trim(),
                Email = email,
                Phone = model.Phone,
                City = model.City,
                Interest = model.Interest,
                CreatedAt = DateTime.Now
            };
            volunteer.PasswordHash = _hasher.HashPassword(volunteer, model.Password);

            // Insert the new row into the Volunteers table
            _context.Volunteers.Add(volunteer);
            await _context.SaveChangesAsync();

            StartSession(volunteer);
            TempData["Message"] = "Welcome, " + volunteer.FullName + "! Your account has been created.";
            return RedirectToAction(nameof(Profile));
        }

        // ============ SIGN IN ============

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl)
        {
            // Cookie: if the user ticked "Remember my email" before, fill it in for them
            string? rememberedEmail = Request.Cookies["RememberEmail"];

            var model = new LoginViewModel
            {
                Email = rememberedEmail ?? string.Empty,
                RememberMe = rememberedEmail != null,
                ReturnUrl = returnUrl
            };
            return View(model);
        }

        // POST: /Account/Login  (receives the Sign in form)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string email = model.Email.Trim().ToLower();

            // Retrieve the volunteer with this email from the database
            var volunteer = await _context.Volunteers.FirstOrDefaultAsync(v => v.Email == email);

            if (volunteer == null ||
                _hasher.VerifyHashedPassword(volunteer, volunteer.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
            {
                ModelState.AddModelError(string.Empty, "The email or password is not correct.");
                return View(model);
            }

            StartSession(volunteer);

            // Cookie: remember the email for 30 days, or forget it
            if (model.RememberMe)
            {
                CookieOptions options = new CookieOptions
                {
                    Expires = DateTime.Now.AddDays(30),
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict
                };
                Response.Cookies.Append("RememberEmail", email, options);
            }
            else
            {
                Response.Cookies.Delete("RememberEmail");
            }

            TempData["Message"] = "Welcome back, " + volunteer.FullName + "!";

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction(nameof(Profile));
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); // remove every value saved in the session
            TempData["Message"] = "You have signed out. See you soon!";
            return RedirectToAction("Index", "Home");
        }

        // ============ PROFILE (Retrieve / Update / Delete) ============

        // GET: /Account/Profile
        public async Task<IActionResult> Profile()
        {
            int? volunteerId = HttpContext.Session.GetInt32("VolunteerId");
            if (volunteerId == null)
            {
                TempData["Error"] = "Please sign in to see your profile.";
                return RedirectToAction(nameof(Login), new { returnUrl = Url.Action(nameof(Profile)) });
            }

            var volunteer = await _context.Volunteers
                .Include(v => v.Registrations)
                .ThenInclude(r => r.Opportunity)
                .FirstOrDefaultAsync(v => v.Id == volunteerId);

            if (volunteer == null)
            {
                // The account no longer exists, so end the session
                HttpContext.Session.Clear();
                return RedirectToAction(nameof(Login));
            }

            // Session values, shown on the page (read on the server with GetString)
            ViewBag.SessionVolunteerId = HttpContext.Session.GetInt32("VolunteerId");
            ViewBag.SessionFullName = HttpContext.Session.GetString("FullName");
            ViewBag.SessionEmail = HttpContext.Session.GetString("Email");
            ViewBag.SessionLoginTime = HttpContext.Session.GetString("LoginTime");
            ViewBag.SessionLastSearch = HttpContext.Session.GetString("LastSearch");

            return View(volunteer);
        }

        // POST: /Account/UpdateProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(ProfileViewModel model)
        {
            int? volunteerId = HttpContext.Session.GetInt32("VolunteerId");
            if (volunteerId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            if (!ModelState.IsValid)
            {
                // Collect the first error message and show it on the profile page
                string firstError = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .FirstOrDefault() ?? "Please check your details.";
                TempData["Error"] = firstError;
                return RedirectToAction(nameof(Profile));
            }

            var volunteer = await _context.Volunteers.FindAsync(volunteerId);
            if (volunteer == null)
            {
                return NotFound();
            }

            // Update the row in the database
            volunteer.FullName = model.FullName.Trim();
            volunteer.Phone = model.Phone;
            volunteer.City = model.City;
            volunteer.Interest = model.Interest;
            _context.Update(volunteer);
            await _context.SaveChangesAsync();

            // Keep the session in step with the new name
            HttpContext.Session.SetString("FullName", volunteer.FullName);

            TempData["Message"] = "Your details have been updated.";
            return RedirectToAction(nameof(Profile));
        }

        // POST: /Account/DeleteAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteAccount()
        {
            int? volunteerId = HttpContext.Session.GetInt32("VolunteerId");
            if (volunteerId == null)
            {
                return RedirectToAction(nameof(Login));
            }

            var volunteer = await _context.Volunteers
                .Include(v => v.Registrations)
                .ThenInclude(r => r.Opportunity)
                .FirstOrDefaultAsync(v => v.Id == volunteerId);

            if (volunteer != null)
            {
                // Give the seats back to the opportunities the volunteer signed up for
                foreach (var registration in volunteer.Registrations)
                {
                    if (registration.Opportunity != null)
                    {
                        registration.Opportunity.Seats++;
                    }
                }

                // Delete the volunteer (their registrations are deleted with them)
                _context.Volunteers.Remove(volunteer);
                await _context.SaveChangesAsync();
            }

            HttpContext.Session.Clear();
            Response.Cookies.Delete("RememberEmail");
            TempData["Message"] = "Your account has been deleted.";
            return RedirectToAction("Index", "Home");
        }

        // Saves the signed-in volunteer's details in the session
        private void StartSession(Volunteer volunteer)
        {
            HttpContext.Session.SetInt32("VolunteerId", volunteer.Id);
            HttpContext.Session.SetString("FullName", volunteer.FullName);
            HttpContext.Session.SetString("Email", volunteer.Email);
            HttpContext.Session.SetString("LoginTime", DateTime.Now.ToString("yyyy-MM-dd HH:mm"));
        }
    }
}
