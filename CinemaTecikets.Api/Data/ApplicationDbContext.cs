using CinemaTecikets.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CinemaTecikets.Api.Data
{
    public class ApplicationDbContext:IdentityDbContext<ApplicationUser>
    {
        public DbSet<Movie> movies { get; set; }
        public DbSet<Cinema> cinemas  { get; set; }
        public DbSet<Category> categories  { get; set; }
        public DbSet<MoviesSupImg> supImgs  { get; set; }
        public DbSet<Actor> Actors  { get; set; }
        public DbSet<Order> Orders  { get; set; }
        public DbSet<OrderItem> OrderItems  { get; set; }
        public DbSet<ApplicationUserOTP> applicationUserOTPs { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<Promotion> promotions { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=ApiCinemaTecikets.Api;" +
                "Integrated Security=True;Connect Timeout=30;Encrypt=True;" +
                "Trust Server Certificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cart>()
                .HasKey(x => new { x.MovieId, x.ApplicationUserId });

            modelBuilder.Entity<Cart>()
                .HasOne(c => c.Movie)
                .WithMany()
                .HasForeignKey(c => c.MovieId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
