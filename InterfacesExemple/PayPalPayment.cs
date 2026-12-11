namespace InterfacesExemple;

internal class PayPalPayment : IPayment
{
    public void Pay(decimal amount)
    {
        Console.WriteLine($"{amount} paid using PayPal.");
    }
}
