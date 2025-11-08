namespace Frontend.Models
{
    // =================== DETAIL CLASS ===================
    public class AddToCartDto
    {
        public int CourseId { get; set; }
        public int ScheduleId { get; set; } // dikirim dari halaman detail class
    }

    public class CheckoutDto
    {
        public int PaymentId { get; set; }
    }

    // =================== CHECKOUT PAGE ===================
    public class UpdateCartSelectionDto
    {
        public int CartId { get; set; }
        public bool IsSelected { get; set; }
    }

    public class CartItemDto
    {
        public int CartId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;

        public decimal CoursePrice { get; set; }

        // 🟢 Tambahan untuk koneksi schedule
        public int ScheduleId { get; set; } // biar tahu jadwal mana yang dipilih
        public DateTime? ScheduleDate { get; set; }

        // 🟡 Properti seleksi
        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                _isSelected = value;
                IsSelectedChanged?.Invoke();
            }
        }

        // Callback ke parent (sinkronisasi SelectAll)
        public Action? IsSelectedChanged { get; set; }
    }

    // =================== CART RESPONSE ===================
    public class CartResponse
    {
        public List<CartItemDto> Carts { get; set; } = new();
        public decimal TotalPrice { get; set; }
    }

    // =================== PAYMENT METHOD ===================
    public class PaymentMethodDto
    {
        public int Id { get; set; }
        public string PaymentName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; }
    }
}
