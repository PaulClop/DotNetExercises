namespace InterfacesExemple;

internal class PaymentProccesor
{
    public void ProccesPayment(IPayment payment, decimal amount)
    {
        payment.Pay(amount);
    }
}
