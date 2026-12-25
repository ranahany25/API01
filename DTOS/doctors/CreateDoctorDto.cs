using API01.Entity.Enum;
using System.ComponentModel.DataAnnotations;

namespace API01.DTOS.doctors
{
    public class CreateDoctorDto
    {
        [Required, MaxLength(100)]
        public string FullName { get; set; } = null!;

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; } = null!;

        [Required, MaxLength(20)]
        public string Phone { get; set; } = null!;

        [Required]
        public DoctorTitle Title { get; set; }

        [Range(0, 70)]
        public int YearsOfExperience { get; set; }

        [Range(1, int.MaxValue)]
        public int ClinicId { get; set; }
    }
}
