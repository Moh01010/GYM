namespace GYM.Models
{
    public class Exercise
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TargetMuscle { get; set; }
        public string Equipment { get; set; }
        public string VideoUrl { get; set; }
        public List<WorkoutProgramExercise> workoutPrograms { get; set; }
    }
}
