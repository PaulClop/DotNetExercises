namespace PolymorphismExemple
{
    // Override
    
    class Animal
    {
        public virtual void Speak()
        {
            Console.WriteLine("The animal makes a sound.");
        }
    }

    class Dog : Animal 
    {
        public override void Speak()
        {
            Console.WriteLine("The dog barks!");
        }
    }

    class Cat : Animal
    {
        public override void Speak()
        {
            Console.WriteLine("The cat meows!");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Animal animal = new Animal();
            //Animal myDog = new Dog();
            //Animal myCat = new Cat();

            //animal.Speak();
            //myDog.Speak();
            //myCat.Speak();

            Calculator calculator = new Calculator();

            Console.WriteLine(calculator.Add(2, 3));
            Console.WriteLine(calculator.Add(2, 3, 4));
            Console.WriteLine(calculator.Add(2.5, 3.7));
        }
    }
}
