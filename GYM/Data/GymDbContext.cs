using GYM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;

namespace GYM.Data
{
    public class GymDbContext : IdentityDbContext<User, IdentityRole<int>, int>
    {
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        public DbSet<User> users { get; set; }
        public DbSet<WorkoutProgram> workoutPrograms { get; set; }
        public DbSet<WorkoutProgramExercise> workoutProgramsExercise { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Exercise> exercises { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }

    }
}
