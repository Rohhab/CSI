namespace AnimalHierarchy;

internal interface IAnimalBuyer<in T>
{
    void Buy(T animal);
}

internal class AnimalBuyer : IAnimalBuyer<Animal>
{
    public void Buy(Animal animal)
    {
        Console.WriteLine($"Bought a {animal.GetType().Name} that makes the sound: {animal.MakeSound()}");
    }
}

internal class DogBuyer : IAnimalBuyer<Dog>
{
    public void Buy(Dog dog)
    {
        Console.WriteLine($"Bought a Dog that makes the sound: {dog.MakeSound()}");
    }
}