using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarePulseASP.Pages
{
    public class PatientLoginModel : PageModel
    {
        [BindProperty]
        public string PatientName { get; set; } = "";

        [BindProperty]
        public string Mrn { get; set; } = "";

        public string? SavedCookieMrn { get; set; }

        public void OnGet()
        {
            // Read existing cookie if present
            SavedCookieMrn = Request.Cookies["CarePulse_MRN"];
            if (!string.IsNullOrEmpty(SavedCookieMrn))
            {
                Mrn = SavedCookieMrn;
            }
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(PatientName) || string.IsNullOrWhiteSpace(Mrn))
            {
                ModelState.AddModelError("", "Please enter both your name and MRN.");
                return Page();
            }

            // 1. Store in Session
            HttpContext.Session.SetString("CurrentPatientName", PatientName);
            HttpContext.Session.SetString("CurrentPatientMrn", Mrn);

            // 2. Store in Cookie (expires in 7 days)
            Response.Cookies.Append("CarePulse_MRN", Mrn, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true
            });

            return RedirectToPage("/Index");
        }
    }
}