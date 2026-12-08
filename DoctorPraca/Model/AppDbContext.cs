using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoctorPraca.Model
{
    public class AppDbContext : DbContext
    {
        public DbSet<Workplace> Workplaces => Set<Workplace>();

        public DbSet<RateType> RateTypes => Set<RateType>();
        public DbSet<WorkSchedule> WorkSchedules => Set<WorkSchedule>();
        public DbSet<WorkEntry> WorkEntries => Set<WorkEntry>();


        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<RateType>()
                .Property(x => x.Rate)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkEntry>()
                .Property(x => x.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<WorkEntry>()
                .Property(x => x.RateSnapshot)
                .HasPrecision(18, 2);

           
           

            // Relacja Workplace -> RateTypes
            modelBuilder.Entity<RateType>()
                .HasOne(x => x.Workplace)
                .WithMany(x => x.RateTypes)
                .HasForeignKey(x => x.WorkplaceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja Workplace -> WorkEntries
            modelBuilder.Entity<WorkEntry>()
                .HasOne(x => x.Workplace)
                .WithMany(x => x.WorkEntries)
                .HasForeignKey(x => x.WorkplaceId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacja RateType -> WorkEntries
            modelBuilder.Entity<WorkEntry>()
                .HasOne(x => x.RateType)
                .WithMany(x => x.WorkEntries)
                .HasForeignKey(x => x.RateTypeId)
                .OnDelete(DeleteBehavior.Restrict);

           
            modelBuilder.Entity<Workplace>()
                .HasIndex(x => x.Name);

            modelBuilder.Entity<WorkEntry>()
                .HasIndex(x => x.Date);
            modelBuilder.Entity<WorkSchedule>()
    .HasIndex(x => new
    {
        x.WorkplaceId,
        x.DayOfWeek,
        x.RateTypeId
    })
    .IsUnique();
        }
    }
}
