using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Gym_Mangement_System.Entities
{
    public class memberShip
    {
        //
        public int Id { get; set; }
        [Required] public int MemberId { get; set; }
        public Member? Member { get; set; }
        [Required] public int PlanId { get; set; }
        public Plan? Plan { get; set; }
        [DataType(DataType.Date)] public DateTime StartDate { get; set; } = DateTime.Today;
        [DataType(DataType.Date)] public DateTime EndDate { get; set; }
        [NotMapped] public string Status => EndDate > DateTime.Now ? "Active" : "Expired";
    }
}

