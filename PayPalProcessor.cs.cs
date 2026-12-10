
namespace Module1
{
    public class PayPalProcessor : PaymentProcessor
    {
        public PayPalProcessor(decimal amount) : base(amount)
        {
        }

        public override void ProcessPayment()
        {
            Console.WriteLine("PayPal Login Verified!");
            Console.WriteLine("PayPal Payment Successful!");
        }
    }
}
