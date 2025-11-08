namespace MyApp.WebAPI.Models
{
    public class PaymentMethod
    {
        public int Id { get; set; }
        public string PaymentName { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsActivated { get; set; }

        public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}