namespace AbstractizationExemple;
// abstract class
internal abstract class Shape
{
    // abstract method 
    public abstract double CalculateArea();

    public void ShowArea()
    {
        Console.WriteLine("Area = " + CalculateArea());
    }
}
