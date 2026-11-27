using System;
namespace lab7_Petshop
{
    public class Animal
    {
        public string Name;
        public int Age;
        public Animal(string animalName, int animalAge)
        {
            Name= animalName;
            Age = animalAge;
            Console.WriteLine("Animal constructor");
        }
        public void Eat()
        {
            Console.WriteLine($"{Name} is eating");
        }
        public virtual void Makesound()
        {
            Console.WriteLine($"{Name} makes a sound");
        }
    }
    public class cat: Animal
    {
        public cat(string catName, int catAge): base(catName, catAge)
        {
        }
        public override void Makesound()
        {
            Console.WriteLine($"{Name}: Meow");
        }
    }
    public class Dog: Animal
    {
        public string Breed;
        public Dog(string dogName, int dogAge, string dogBreed) : base(dogName, dogAge)
        {
            Breed = dogBreed;
            Console.WriteLine("Dog constructor");
        }
        public void Fetch()
        {
            Console.WriteLine($"{Name} brings the ball");
        }
        public override void Makesound()
        {
            Console.WriteLine($"{Name}: Woof");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            Dog dog = new Dog("Karabaş", 3, "kangal");
            dog.Eat();
            dog.Fetch();
            Console.WriteLine($"Dog name: {dog.Name}, Age: {dog.Age}, Breed: {dog.Breed}");
            Animal[] animals = new Animal[]
            {
                dog,
                new cat("Tekir",2)
            };
            foreach (Animal animal in animals)
            {
                animal.Makesound();
            }
        }
    }



























}
