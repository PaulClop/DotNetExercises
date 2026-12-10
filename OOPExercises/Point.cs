namespace OOPExercises;

internal class Point
{
    private double x;
    private double y;

    public Point(double x, double y)
    {
        this.x = x;
        this.y = y;
    }

    public Point() : this(0, 0) { }

    public void Read()
    {
        Console.Write("x = ");
        x = double.Parse(Console.ReadLine());

        Console.Write("y = ");
        y = double.Parse(Console.ReadLine());

        Console.WriteLine();
    }

    public void Write()
    {
        Console.WriteLine($"x = {x}");
        Console.WriteLine($"y = {y}");
    }

    public static double Distance(Point x, Point y)
    {
        double dx = x.x - y.x;
        double dy = x.y - y.y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}

internal class Triangle
{
    private Point a;
    private Point b;
    private Point c;

    public Triangle(Point a, Point b, Point c)
    {
        this.a = a;
        this.b = b;
        this.c = c;
    }

    public Triangle(double x1, double y1, double x2, double y2, double x3, double y3)
        : this(new Point(x1, y1), new Point(x2, y2), new Point(x3, y3)) { }

    public Triangle() : this(new Point(), new Point(), new Point()) { }

    public void Read()
    {
        Console.WriteLine("Point A:");
        a.Read();

        Console.WriteLine("Point B:");
        b.Read();

        Console.WriteLine("Point C:");
        c.Read();
    }

    public void Write()
    {
        Console.WriteLine("Point A:");
        a.Write();

        Console.WriteLine("Point B:");
        b.Write();

        Console.WriteLine("Point C:");
        c.Write();
    }

    public double Perimeter()
    {
        return Point.Distance(a, b) + Point.Distance(b, c) + Point.Distance(c, a);
    }

    public double Area()
    {
        double ab = Point.Distance(a, b);
        double bc = Point.Distance(b, c);
        double ca = Point.Distance(c, a);

        double s = (ab + bc + ca) / 2;
        double product = s * (s - ab) * (s - bc) * (s - ca);

        return Math.Sqrt(Math.Max(0, product));
    }
}