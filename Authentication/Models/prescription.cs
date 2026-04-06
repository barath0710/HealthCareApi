namespace HealthcareAPI.Models
{
    public class Prescription
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public string Notes { get; set; }
        public string Medicines { get; set; }
    }
}