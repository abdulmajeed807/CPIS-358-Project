using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CarePulseASP.Pages
{
    public class IndexModel : PageModel
    {
        public string DisplayPatientName { get; set; } = "Guest Patient";
        public string DisplayMrn { get; set; } = "Not Logged In";

        public void OnGet()
        {
            var sessionName = HttpContext.Session.GetString("CurrentPatientName");
            var sessionMrn = HttpContext.Session.GetString("CurrentPatientMrn");
            var cookieMrn = Request.Cookies["CarePulse_MRN"];

            if (!string.IsNullOrEmpty(sessionName))
            {
                DisplayPatientName = sessionName;
            }

            if (!string.IsNullOrEmpty(sessionMrn))
            {
                DisplayMrn = sessionMrn;
            }
            else if (!string.IsNullOrEmpty(cookieMrn))
            {
                DisplayMrn = $"{cookieMrn} (Remembered via Cookie)";
            }
        }
    }
}