abstract class Animal
{
    public Animal(string name)
    {
        Console.WriteLine(name);
    }
}

class Dog : Animal
{
    public  Dog():this("Unknown")
    {
        Console.WriteLine("Dog created");
    }
    public Dog(string name):base(name)
    {
    }
}
class Factory<T> where T : Animal, new()
{
    public T Create() => new T();
}

class Program
{
    static void Main()
    {
        Factory<Dog> factory = new();
        Dog dog = factory.Create();
    }
}