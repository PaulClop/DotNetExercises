using System.Reflection.Metadata;

namespace ClassesAndObjects
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();
            car1.Model = "Ford";
            car1.Speed = 40;

            var car2 = new Car("BMW", 60);

            var car3 = new Car("Dacia");

            Console.WriteLine($"The speed of {car3.Model} is {car3.Speed}");

            car3.AccelerateSpeed(40);

            Console.WriteLine($"The speed of {car3.Model} is {car3.Speed}.");

            //use of static method/class
            var acceptedModels = CarHelper.GetAcceptedModels();

            var model = Console.ReadLine();

            if (!acceptedModels.Contains(model))
                Console.WriteLine("Model is not accepted!");

            var distance = car3.CalculateDistance(800);
            Console.WriteLine(distance);
        }
    }
}
