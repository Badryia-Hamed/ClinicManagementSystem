using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.DTOs.Doctor
{
    public class CreateDoctorDto
    {
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Title { get; set; }
        public int ClinicId { get; set; }
        public int YearsOfExperience { get; set; }
    }
}
