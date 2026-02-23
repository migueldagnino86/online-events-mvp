using EventService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Infrastructure.Persistence
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Event> Events => Set<Event>();
        public DbSet<EventZone> EventZones => Set<EventZone>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Event>(e =>
            {
                e.ToTable("events");
                e.HasKey(x => x.Id);

                e.Property(x => x.Id).HasColumnName("id");
                e.Property(x => x.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
                e.Property(x => x.Description).HasColumnName("description");

                e.Property(x => x.StartsAtUtc).HasColumnName("starts_at_utc").IsRequired();
                e.Property(x => x.EndsAtUtc).HasColumnName("ends_at_utc").IsRequired();

                e.Property(x => x.VenueName).HasColumnName("venue_name").HasMaxLength(200);
                e.Property(x => x.City).HasColumnName("city").HasMaxLength(100);
                e.Property(x => x.Country).HasColumnName("country").HasMaxLength(100);

                e.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

                e.HasMany(x => x.Zones)
                 .WithOne()
                 .HasForeignKey(z => z.EventId)
                 .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<EventZone>(z =>
            {
                z.ToTable("event_zones");
                z.HasKey(x => x.Id);

                z.Property(x => x.Id).HasColumnName("id");
                z.Property(x => x.EventId).HasColumnName("event_id").IsRequired();

                z.Property(x => x.Name).HasColumnName("name").HasMaxLength(120).IsRequired();
                z.Property(x => x.Capacity).HasColumnName("capacity").IsRequired();

                z.Property(x => x.PriceAmount).HasColumnName("price_amount").HasPrecision(12, 2).IsRequired();
                z.Property(x => x.PriceCurrency).HasColumnName("price_currency").HasMaxLength(3).IsRequired();

                z.Property(x => x.CreatedAtUtc).HasColumnName("created_at_utc").IsRequired();

                z.HasIndex(x => new { x.EventId, x.Name }).IsUnique();
                z.HasIndex(x => x.EventId).HasDatabaseName("ix_event_zones_event_id");
            });
        }
    }
}
