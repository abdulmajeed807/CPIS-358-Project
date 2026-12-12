using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarePulseASP.Pages
{
    public class PatientLoginModel : PageModel
    {
        [BindProperty]
        public string patientLoginId { get; set; } = "";

        [BindProperty]
        public string patientPassword { get; set; } = "";

        [BindProperty]
        public string PatientName { get; set; } = "";

        [BindProperty]
        public string Mrn { get; set; } = "";

        public string? SavedCookieMrn { get; set; }

        public void OnGet()
        {
            SavedCookieMrn = Request.Cookies["CarePulse_MRN"];
            if (!string.IsNullOrEmpty(SavedCookieMrn))
            {
                patientLoginId = SavedCookieMrn;
                Mrn = SavedCookieMrn;
            }
        }

        public IActionResult OnPost()
        {
            string activeId = !string.IsNullOrWhiteSpace(patientLoginId) ? patientLoginId : Mrn;
            string activeName = !string.IsNullOrWhiteSpace(PatientName) ? PatientName : $"Patient ({activeId})";

            if (string.IsNullOrWhiteSpace(activeId))
            {
                return Page();
            }

            
            HttpContext.Session.SetString("CurrentPatientName", activeName);
            HttpContext.Session.SetString("CurrentPatientMrn", activeId);

            
            Response.Cookies.Append("CarePulse_MRN", activeId, new CookieOptions
            {
                Expires = DateTimeOffset.UtcNow.AddDays(7),
                HttpOnly = true
            });

            return RedirectToPage("/Index");
        }
    }
}
