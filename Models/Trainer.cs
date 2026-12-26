using static System.Collections.Specialized.BitVector32;

namespace G_NET106_MVC_02.Models
{
    public class Trainer : GymUser
    {
        public DateTime HireDate { get; set; }
        public Speciality Speciality { get; set; }
        public ICollection<Session> Sessions { get; set; } = new HashSet<Session>();
    }
}
