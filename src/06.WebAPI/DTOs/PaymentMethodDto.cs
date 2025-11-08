namespace MyApp.WebAPI.DTOs
{
    public class PaymentMethodDto
    {
        public int Id { get; set; }
        public string PaymentName { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsActivated { get; set; }

    }

    // create Dto
    public class CreatePaymentMethodDto
    {
        public string PaymentName { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; } = true;
    }

    // update PayementMethod Dto
    public class UpdatePaymentMethodDto
    {
        public string PaymentName { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsActivated { get; set; } = true;
    }



}
