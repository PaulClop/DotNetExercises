namespace PolymorphismExemple;
// Overload
internal class Calculator
{
    // add 2 int
    public int Add(int a, int b)
    {
        return a + b;
    }

    // add 3 int
    public int Add(int a, int b, int c)
    {
        return a + b + c;
    }

    // add 2 doubles
    public double Add(double a, double b)
    {
        return a + b;
    }
}
