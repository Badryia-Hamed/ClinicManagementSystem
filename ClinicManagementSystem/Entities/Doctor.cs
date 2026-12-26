using ClinicManagementSystem.Entities.Enums;

namespace ClinicManagementSystem.Entities
{
    public class Doctor : BaseEntity<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public Title Title { get; set; }
        public int YearsOfExperience { get; set; }

        public int clinicId { get; set; }
        public Clinic clinic { get; set; }
    }
}
