namespace Frontend.Models
{
    public class TransactionModel
    {
        public int InvoiceId { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = "";
        public string Email { get; set; } = "";
        public decimal TotalPaid { get; set; }
        public int ItemCount { get; set; }
        public DateTime InvoiceDate { get; set; }

        // ✅ Properti tambahan biar cocok dengan Dashboard.razor
        public string InvoiceNumber => $"INV{InvoiceId:000}";
        public DateTime TransactionDate => InvoiceDate;
        public string TransactionDetails => $"{ItemCount} item(s) - IDR {TotalPaid:n0}";

        // ✅ Property tambahan sebelumnya
        public string InvoiceCode => $"INV{InvoiceId:000}";
        public List<CourseModel> Items { get; set; } = new();
    }
}
