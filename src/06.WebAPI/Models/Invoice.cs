namespace MyApp.WebAPI.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        public int PaymentId { get; set; }

        public int UserId { get; set; }

        public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;

        public decimal TotalPaid { get; set; }

        public int ItemCount { get; set; }

        public virtual PaymentMethod? PaymentMethod { get; set; }
        public virtual User? User { get; set; }
    }
}