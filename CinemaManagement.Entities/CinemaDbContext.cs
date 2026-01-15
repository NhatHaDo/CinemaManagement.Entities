using Microsoft.EntityFrameworkCore;
using CinemaManagement.Entities.Models;

namespace CinemaManagement.Entities
{
    public class CinemaDbContext : DbContext
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options)
            : base(options)
        {
        }
        public CinemaDbContext() : base()
        {
        }
        
        // DbSets - Ánh xạ tới các bảng
        public DbSet<Movie> Movies { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Seat> Seats { get; set; }
        public DbSet<Showtime> Showtimes { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketDetail> TicketDetails { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CẤU HÌNH QUAN HỆ GIỮA CÁC ENTITY

            // Showtime - Movie (Many-to-One)
            modelBuilder.Entity<Showtime>()
                .HasOne(s => s.Movie)
                .WithMany(m => m.Showtimes)
                .HasForeignKey(s => s.MovieID)
                .OnDelete(DeleteBehavior.Restrict);

            // Showtime - Room (Many-to-One)
            modelBuilder.Entity<Showtime>()
                .HasOne(s => s.Room)
                .WithMany(r => r.Showtimes)
                .HasForeignKey(s => s.RoomID)
                .OnDelete(DeleteBehavior.Restrict);

            // Seat - Room (Many-to-One)
            modelBuilder.Entity<Seat>()
                .HasOne(s => s.Room)
                .WithMany(r => r.Seats)
                .HasForeignKey(s => s.RoomID)
                .OnDelete(DeleteBehavior.Cascade);

            // Ticket - Showtime (Many-to-One)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.Showtime)
                .WithMany(s => s.Tickets)
                .HasForeignKey(t => t.ShowtimeID)
                .OnDelete(DeleteBehavior.Restrict);

            // Ticket - User (Many-to-One)
            modelBuilder.Entity<Ticket>()
                .HasOne(t => t.User)
                .WithMany(u => u.Tickets)
                .HasForeignKey(t => t.UserID)
                .OnDelete(DeleteBehavior.SetNull);

            // TicketDetail - Ticket (Many-to-One)
            modelBuilder.Entity<TicketDetail>()
                .HasOne(td => td.Ticket)
                .WithMany(t => t.TicketDetails)
                .HasForeignKey(td => td.TicketID)
                .OnDelete(DeleteBehavior.Cascade);

            // TicketDetail - Seat (Many-to-One)
            modelBuilder.Entity<TicketDetail>()
                .HasOne(td => td.Seat)
                .WithMany(s => s.TicketDetails)
                .HasForeignKey(td => td.SeatID)
                .OnDelete(DeleteBehavior.Restrict);

            // User - Role (Many-to-One)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleID)
                .OnDelete(DeleteBehavior.Restrict);

            // CẤU HÌNH UNIQUE CONSTRAINT

            // Username phải unique
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // RoleName phải unique
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            // Không trùng ghế trong 1 phòng
            modelBuilder.Entity<Seat>()
                .HasIndex(s => new { s.RoomID, s.SeatRow, s.SeatNumber })
                .IsUnique();

            // Không trùng lịch chiếu trong 1 phòng
            modelBuilder.Entity<Showtime>()
                .HasIndex(s => new { s.RoomID, s.ShowDate, s.ShowTime })
                .IsUnique();

            // Không trùng ghế trong 1 vé
            modelBuilder.Entity<TicketDetail>()
                .HasIndex(td => new { td.TicketID, td.SeatID })
                .IsUnique();
        }
    }
}