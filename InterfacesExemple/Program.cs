namespace InterfacesExemple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PaymentProccesor paymentProccesor = new PaymentProccesor();

            var paymentv1 =(IPayment) new CreditCardPayment();
            IPayment paymentv2 = new PayPalPayment();

            paymentProccesor.ProccesPayment(paymentv1, 100);
            paymentProccesor.ProccesPayment(paymentv2, 200);
        }
    }
}
