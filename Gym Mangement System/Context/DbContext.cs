using Gym_Mangement_System.Entities;
using Microsoft.EntityFrameworkCore;

namespace Gym_Mangement_System.Context
{
    public class GymDbContext(DbContextOptions<GymDbContext> options) : DbContext(options)
    {
        public DbSet<Member> Members => Set<Member>();
        public DbSet<Trainer> Trainers => Set<Trainer>();
        public DbSet<Plan> Plans => Set<Plan>();
        public DbSet<Session> Sessions => Set<Session>();
        public DbSet<Membership> Memberships => Set<Membership>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Person>().OwnsOne(x => x.Address, a => {
                a.Property(x => x.BuildingNumber).HasMaxLength(30);
                a.Property(x => x.Street).HasMaxLength(100);
                a.Property(x => x.City).HasMaxLength(80);
            });
            modelBuilder.Entity<Member>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<Member>().HasIndex(x => x.Phone).IsUnique();
            modelBuilder.Entity<Trainer>().HasIndex(x => x.Email).IsUnique();
            modelBuilder.Entity<Trainer>().HasIndex(x => x.Phone).IsUnique();
            modelBuilder.Entity<Plan>().ToTable(t => t.HasCheckConstraint("CK_Plan_DurationDays", "[DurationDays] BETWEEN 1 AND 365"));
            modelBuilder.Entity<Session>().ToTable(t => {
                t.HasCheckConstraint("CK_Session_Capacity", "[Capacity] BETWEEN 1 AND 25");
                t.HasCheckConstraint("CK_Session_Dates", "[EndDate] > [StartDate]");
            });
            modelBuilder.Entity<Session>().HasOne(x => x.Trainer).WithMany(x => x.Sessions).HasForeignKey(x => x.TrainerId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Membership>().HasOne(x => x.Member).WithMany(x => x.Memberships).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Membership>().HasOne(x => x.Plan).WithMany(x => x.Memberships).HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
        }
    }
//
}
