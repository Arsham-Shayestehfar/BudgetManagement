namespace SazmanYar.Application.Dto.Payment
{
    public class AddPaymentDto
    {

        public string Title { get; set; }
        public long Price { get; set; }
        public DateTime DateTime { get; set; }
        public long BudgetAssignmentId { get; set; }
        public long PaymentMethodId { get; set; }
        public Guid UserId { get; set; }

    }
}
