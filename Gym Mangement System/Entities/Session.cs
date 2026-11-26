namespace Gym_Mangement_System.Entities
{
    public class Session:BaseEntity
    {
      //
       public string Description { get; set; }
       public int  Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
