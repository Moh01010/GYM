using Microsoft.AspNetCore.Identity;

namespace GYM.Models
{
    public class User: IdentityUser<int>
    {
        
        public int Age { get; set; }
        public float Weight { get; set; }
        public float Height { get; set; }
        public string Goal { get; set; }
        public int Level { get; set; }
        public List<WorkoutProgram> workoutPrograms { get; set; }
        public List<Order> orders { get; set; }
    }
}
