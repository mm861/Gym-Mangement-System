using System.ComponentModel.DataAnnotations;

namespace Gym_Mangement_System.Entities
{
    public abstract class person
    {
        public int Id { get; set; }
        [Required, StringLength(50)] public string Name { get; set; } = string.Empty;
        [Required, EmailAddress, StringLength(100)] public string Email { get; set; } = string.Empty;
        [Required, RegularExpression(@"^(010|011|012|015)[0-9]{8}$", ErrorMessage = "Enter a valid Egyptian mobile number.")]
        [StringLength(11, MinimumLength = 11)] public string Phone { get; set; } = string.Empty;
        [DataType(DataType.Date)] public DateTime? DateOfBirth { get; set; }
        [StringLength(20)] public string? Gender { get; set; }
        public Address Address { get; set; } = new();//
    }
}
