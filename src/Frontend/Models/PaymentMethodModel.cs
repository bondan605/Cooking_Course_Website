using System.ComponentModel.DataAnnotations;

namespace Frontend.Models
{
    public class PaymentMethodModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Payment method name wajib diisi.")]
        public string PaymentName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
    }

    public class CreatePaymentsModel
    { 
        public string PaymentName { get; set; } = string.Empty ;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
    }
    public class PaymentMethodModelUpdatePaymentsModel
    { 
        public string PaymentName { get; set; } = string.Empty ;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
    }
}
