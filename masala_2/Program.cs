
using System.Net.Http.Headers;

class Pair<TFirst, TSecond>
{
    public TFirst First {get; private set;}
    public TSecond Second {get; private set;}

    public Pair(TFirst first, TSecond second)
    {
        First = first;
        Second = second;
    }

    public void UpdateFirst(TFirst value) => First = value;
    public void UpdateSecond(TSecond value) => Second = value;

    public TFirst GetFirst() => First;

    public TSecond GetSecond() => Second;
    public void Display() => Console.WriteLine($"{First} - {Second}");

}

class Program
{
    static void Main()
    {
        // Test 1 — Student ID and Name
        Pair<int, string> student = new(1, "Samar");
        student.Display();// 1, "Samar"; 

        student.UpdateSecond("Ali");
        student.Display(); // 1, "Ali"

        // Test 2 — Product and Price
        Pair<string, decimal> product = new("Laptop", 1200m);
        product.Display(); // Laptop, 1200m

        product.UpdateSecond(1500m);
        product.Display();// Laptop", 1500m

        // Test 3 — Username and Status
        Pair<string, bool> user = new("John", false);

        user.UpdateSecond(true);
        user.Display();//"John", True

        // Test 4 — Same data types
        Pair<int, int> coordinates = new(10, 20);

        coordinates.UpdateFirst(50);
        coordinates.Display(); // 50, 20

        // Test 5 — Return values
        string name = student.GetSecond(); // Ali
        decimal price = product.GetSecond(); // 1500m

        Console.WriteLine(name);
        Console.WriteLine(price);
    }
}