using Frontend.Models;

namespace Frontend.Services.Interface
{
    public interface ITransactionService
    {
        Task<List<TransactionModel>> GetAllAsync();
        Task<TransactionModel?> GetDetailAsync(int invoiceId);
    }
}

