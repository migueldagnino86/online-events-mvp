using Microsoft.EntityFrameworkCore;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence
{
    public sealed class NotificationDbContext : DbContext
    {
        public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options) { }

        public DbSet<ProcessedMessage> ProcessedMessages => Set<ProcessedMessage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProcessedMessage>(e =>
            {
                e.ToTable("processed_messages");
                e.HasKey(x => x.MessageId);

                e.Property(x => x.MessageId).HasColumnName("message_id").HasMaxLength(100);
                e.Property(x => x.ProcessedAtUtc).HasColumnName("processed_at_utc").IsRequired();
            });
        }
    }
}
