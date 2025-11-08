namespace Frontend.Models
{
    public class InvoiceItem
    {
        public int InvoiceId { get; set; }
        public decimal TotalPaid { get; set; }
        public int ItemCount { get; set; }
        public DateTime InvoiceDate { get; set; }

        public string InvoiceNumber => $"SOU0000{InvoiceId}";
    }

    public class InvoiceDetailDto
    {
        public int InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public decimal TotalPaid { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime Schedule { get; set; }
        public decimal Price { get; set; }
    }
}