using CarePulseASP.Data;
using CarePulseASP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CarePulseASP.Pages
{
    public class SummaryModel : PageModel
    {
        private readonly AppDbContext _db;
        public SummaryModel(AppDbContext db) => _db = db;

        public List<Appointment> Appointments { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty]
        public Appointment NewAppointment { get; set; } = new();

        // RETRIEVE + CASE-INSENSITIVE SEARCH
        public async Task OnGetAsync()
        {
            var query = _db.Appointments.AsQueryable();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                string term = SearchTerm.Trim().ToLower();
                query = query.Where(a =>
                    a.PatientName.ToLower().Contains(term) ||
                    a.DoctorName.ToLower().Contains(term) ||
                    a.Department.ToLower().Contains(term));
            }

            Appointments = await query.ToListAsync();
        }

        // INSERT
        public async Task<IActionResult> OnPostAddAsync()
        {
            if (!ModelState.IsValid)
            {
                await OnGetAsync();
                return Page();
            }

            _db.Appointments.Add(NewAppointment);
            await _db.SaveChangesAsync();
            return RedirectToPage();
        }

        // UPDATE
        public async Task<IActionResult> OnPostCompleteAsync(int id)
        {
            var item = await _db.Appointments.FindAsync(id);
            if (item != null)
            {
                item.Status = "Completed";
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }

        // DELETE
        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var item = await _db.Appointments.FindAsync(id);
            if (item != null)
            {
                _db.Appointments.Remove(item);
                await _db.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}