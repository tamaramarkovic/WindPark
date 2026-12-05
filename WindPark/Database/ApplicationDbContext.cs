using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WindPark.Models;

namespace WindPark.Database
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions options) : base(options) { }

        public DbSet<WindTurbine> WindTurbines { get; set; }

        public DbSet<WindSpeedSettings> WindSpeedSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<WindTurbine>(entityBuilder =>
            {
                entityBuilder.HasKey(windTurbine => windTurbine.Id);

                entityBuilder.Property(windTurbine => windTurbine.InstalledPower).IsRequired();
                entityBuilder.Property(windTurbine => windTurbine.PositionX).IsRequired();
                entityBuilder.Property(windTurbine => windTurbine.PositionY).IsRequired();

                entityBuilder
                    .HasOne(windTurbine => windTurbine.User)
                    .WithMany(user => user.WindTurbines)
                    .HasForeignKey(windTurbine => windTurbine.UserId);
            });

            modelBuilder.Entity<WindSpeedSettings>(entityBuilder =>
            {
                entityBuilder.HasKey(windSpeedSettings => windSpeedSettings.Id);

                entityBuilder.Property(windSpeedSettings => windSpeedSettings.Min).IsRequired();
                entityBuilder.Property(windSpeedSettings => windSpeedSettings.Full).IsRequired();
                entityBuilder.Property(windSpeedSettings => windSpeedSettings.Max).IsRequired();
            });
        }
    }
}