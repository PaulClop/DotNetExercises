namespace AbstractizationExemple
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape circle = new Circle(5);
            Shape rectangle = new Rectangle(4, 6);

            circle.ShowArea();
            rectangle.ShowArea();
        }
    }
}
