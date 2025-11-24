using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GYM.Models
{
    public class WorkoutProgram
    {
        
        public int Id { get; set; }
        public string MyProperty { get; set; }
        [ForeignKey("User")]
        public int User_id { get; set; }
        public virtual User User { get; set; }=new User();
        public List<WorkoutProgramExercise> workoutPrograms { get; set; }
    }
}
