namespace InheritanceExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog();
            dog.Name = "Rex"; // inherited from Animal

            dog.Bark(); // defined in Dog
            dog.Eat(); // inherited from Animal
        }
    }
}
