using System.ComponentModel.DataAnnotations;

namespace CarePulseASP.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        [Required] public string PatientName { get; set; } = "";
        [Required] public string DoctorName { get; set; } = "";
        [Required] public string Department { get; set; } = "";
        [Required] public string VisitDate { get; set; } = "";
        public string Status { get; set; } = "Scheduled";
    }
}