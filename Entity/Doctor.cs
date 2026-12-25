using API01.Entity.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API01.Entity
{
    public class Doctor :BaseEntity
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public DoctorTitle Title { get; set; }
        public int YearsOfExperience { get; set; }

        public int ClinicId { get; set; }
        public Clinic Clinic { get; set; } = null!;
    }
}
