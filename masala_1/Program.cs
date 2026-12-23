
class Storage<T>
{
    public T Value {get; private set;}
    public Storage(T value)
    {
        Value = value;
    }
    public void UpdateValue(T newValue)
    {
        Value = newValue;
    }
    public T GetValue()
    {
        return Value;
    }
    
    public void DisplayValue()
    {
        Console.WriteLine(Value);
    }
}

class Program
{
    static void Main()
    {
        // Test 1 — Integer
        Storage<int> number = new(100);

        number.DisplayValue(); // 100
        number.UpdateValue(500);
        number.DisplayValue(); // 500

        // Test 2 — String
        Storage<string> name = new("Samar");

        name.DisplayValue(); // Samar
        name.UpdateValue("Ali");
        name.DisplayValue(); // Ali

        // Test 3 — Double
        Storage<double> price = new(99.99);

        double result = price.GetValue();
        Console.WriteLine(result); /// 99.99

        // Test 4 — Boolean
        Storage<bool> status = new(false);

        status.UpdateValue(true);
        status.DisplayValue(); // true
    }
}