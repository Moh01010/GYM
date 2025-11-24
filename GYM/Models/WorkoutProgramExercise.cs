using System.ComponentModel.DataAnnotations.Schema;

namespace GYM.Models
{
    public class WorkoutProgramExercise
    {
        public int Id { get; set; }
        public int Sets { get; set; }
        public int Reps { get; set; }
        [ForeignKey("WorkoutProgram")]
        public int WorkoutProgramId { get; set; }
        [ForeignKey("Exercise")]
        public int ExerciseId { get; set; }
        public virtual WorkoutProgram WorkoutProgram { get; set; } = new WorkoutProgram();
        public virtual Exercise Exercise { get; set; } = new Exercise();
    }
}
