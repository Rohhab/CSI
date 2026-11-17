using System.Reflection.Metadata;

namespace AnimalHierarchy;

internal partial class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IAnimalProducer<Dog> dogProducer = new DogProducer();
        var eagleProducer = new EagleProducer();
        var sharkProducer = new SharkProducer();

        IAnimalProducer<Animal> animalProducerz = new AnimalProducer();

        animalProducerz = dogProducer;
        IAnimalProducer<Animal> animalProducer1 = eagleProducer;
        IAnimalProducer<Animal> animalProducer2 = eagleProducer;
        IAnimalProducer<Animal> animalProducer3 = sharkProducer;

        var dog = animalProducer1.Produce();
        var eagle = animalProducer2.Produce();
        var shark = animalProducer3.Produce();

        Console.WriteLine(dog.MakeSound());
        Console.WriteLine(eagle.MakeSound());
        Console.WriteLine(shark.MakeSound());

        // Contravariant
        //IAnimalBuyer<Animal> animalBuyer = new AnimalBuyer();
        //IAnimalBuyer<Dog> dogBuyer = new DogBuyer();

        // Covariant
        //IAnimalProducer<Animal> animalProducer = new AnimalProducer();
        //IAnimalProducer<Dog> dogProducer66 = new DogProducer();
    }
}