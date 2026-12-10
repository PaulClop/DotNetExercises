namespace OOPExercises
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Point p1 = new Point();
            p1.Read();

            Point p2 = new Point();
            p2.Read();

            var origin = new Point();

            p1.Write();
            p2.Write();

            Console.WriteLine($"Distance P1 {Point.Distance(p1, origin)}");
            Console.WriteLine($"Distance P2 {Point.Distance(origin, p2)}");
            Console.WriteLine($"Distance between points {Point.Distance(p1, p2)}");

        }
    }
}
