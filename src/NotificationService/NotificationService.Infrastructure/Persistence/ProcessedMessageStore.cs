using Microsoft.EntityFrameworkCore;
using NotificationService.Application.Abstractions;
using NotificationService.Domain.Entities;

namespace NotificationService.Infrastructure.Persistence
{
    public sealed class ProcessedMessageStore : IProcessedMessageStore
    {
        private readonly NotificationDbContext _db;

        public ProcessedMessageStore(NotificationDbContext db) => _db = db;

        public Task<bool> WasProcessedAsync(string messageId, CancellationToken ct)
            => _db.ProcessedMessages.AsNoTracking().AnyAsync(x => x.MessageId == messageId, ct);

        public async Task MarkProcessedAsync(string messageId, CancellationToken ct)
        {
            // insert once, ignore duplicates
            _db.ProcessedMessages.Add(new ProcessedMessage
            {
                MessageId = messageId,
                ProcessedAtUtc = DateTimeOffset.UtcNow
            });

            try
            {
                await _db.SaveChangesAsync(ct);
            }
            catch (DbUpdateException)
            {
                // possible race/duplicate in concurrent processing - treat as already processed
            }
        }
    }
}
