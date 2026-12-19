using Poktco.Core.Enums;

namespace Poktco.Core.Models.Entites
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime PaidAt { get; set; }
        public string? CheckoutId { get; set; }
        public string? TransactionId { get; set; }
        public int? OrderId { get; set; }
        public Order? Order { get; set; }
    }
}
