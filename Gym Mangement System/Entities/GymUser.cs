using Gym_Mangement_System.Entities.Enums;

namespace Gym_Mangement_System.Entities
{
    public class GymUser:BaseEntity
    {
        //
        public string Name { get; set; }
        public string Email { get; set; }
        public int Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public Address Address { get; set; }
    }
}
