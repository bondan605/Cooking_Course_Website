using Frontend.Models;

namespace Frontend.Services.Interface
{
    public interface IPaymentMethodService
    {
        Task<PagedResponse<IEnumerable<PaymentMethodModel>>> GetPaymentPerPageAsync (
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "id",
            string sortDirection = "asc",
            string? search = null);

        Task<PaymentMethodModel?> GetPaymentByIdAsync(int id);
        Task<PaymentMethodModel> CreatePaymentAsync(PaymentMethodModel payment);
        Task<PaymentMethodModel?> UpdatePaymentAsync(int id, PaymentMethodModel updatePayment);
        Task<bool> DeletePaymentAsync(int id);

    }
}
