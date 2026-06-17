using TransactionApi.Models.DTO;

namespace TransactionApi.Services.Contract
{
    public interface ITransactionService
    {
        Task<bool> ProcessTransactionAsync(TransactionRequestDto request);
    }
}
