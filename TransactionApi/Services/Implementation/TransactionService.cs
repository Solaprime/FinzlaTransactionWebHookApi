using Microsoft.EntityFrameworkCore;
using TransactionApi.Entities;
using TransactionApi.Models.DTO;
using TransactionApi.Repository;
using TransactionApi.Services.Contract;

namespace TransactionApi.Services.Implementation
{
    public class TransactionService : ITransactionService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TransactionService> _logger;
        public TransactionService(ApplicationDbContext context, ILogger<TransactionService> logger)
        {
            _context = context;
            _logger = logger;
        }
        public async Task<bool> ProcessTransactionAsync(TransactionRequestDto request)
        {
            _logger.LogInformation("Processing transaction {TransactionId}", request.TransactionId);

            var exists = await _context.Transactions
            .AnyAsync(x => x.ExternalTransactionId == request.TransactionId);

            if (exists)
            {
                _logger.LogWarning("Duplicate transaction ignored {TransactionId}", request.TransactionId);
                return false; // already processed

            }

            // 2. Save transaction
            var transaction = new Transaction
            {
                Id = Guid.NewGuid(),
                ExternalTransactionId = request.TransactionId,
                Amount = request.Amount,
                Currency = request.Currency,
                Status = request.Status,
                CreatedAt = DateTime.UtcNow
            };

            await _context.Transactions.AddAsync(transaction);

            // 3. Derived computation (simple fee = 1%)
            var fee = request.Amount * 0.01m;

            var summary = new TransactionSummary
            {
                Id = Guid.NewGuid(),
                TransactionId = transaction.Id,
                Fee = fee,
                NetAmount = request.Amount - fee,
                CreatedAt = DateTime.UtcNow
            };

            await _context.TransactionSummaries.AddAsync(summary);

            await _context.SaveChangesAsync();
            _logger.LogInformation("Transaction processed successfully {TransactionId}", request.TransactionId);

            return true;
        }
    }
}
