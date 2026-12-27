using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.DTOs.Doctor
{
    public class DoctorDto 
    {
        public int Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Title { get; set; }
        public string ClinicName { get; set; } = null;
        public int ClinicId { get; set; }
        public int YearsOfExperience { get; set; }
    }
}
