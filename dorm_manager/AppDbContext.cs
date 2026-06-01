    using Microsoft.EntityFrameworkCore;
using dorm_manager.Entity;
namespace dorm_manager
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Accounts> Accounts { get; set; }
        public DbSet<Dormitories> Dormitories { get; set; }
        public DbSet<Registrations> Registrations { get; set; }
        public DbSet<Notifications> Notifications { get; set; }
        public DbSet<Facility> Facilities { get; set; }
        public DbSet<RoomFacility> RoomFacilities { get; set; }
        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasOne(s => s.Room)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.RoomId);
            modelBuilder.Entity<RoomFacility>()
                .HasKey(rf => new { rf.roomId, rf.facilityId });

            modelBuilder.Entity<RoomFacility>()
                .HasOne(rf => rf.Room)
                .WithMany(r => r.RoomFacilities)
                .HasForeignKey(rf => rf.roomId);

            modelBuilder.Entity<RoomFacility>()
                .HasOne(rf => rf.Facility)
                .WithMany(f => f.RoomFacilities)
                .HasForeignKey(rf => rf.facilityId);
        }
    }
}
