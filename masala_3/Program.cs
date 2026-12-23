
static class Utility
{
    public static void Swap<T>(ref T first,ref  T second )
    {
        T temp = first;
        first = second;
        second = temp;

        // (first, second) = (second, first);
    }
}
/*
C# uses pass by value by default. 
Even though string is a reference type, a copy of the reference is passed to the method. 
Therefore, swapping the local references does not affect the original variables.
*/
class Program
{
    static void Main()
    {
        
        // Test 1
        int a = 10;
        int b = 20;

        Utility.Swap<int>( ref a,  ref b);

        Console.WriteLine($"{a} - {b}");

        // Test 2
        string first = "Adham";
        string second = "Ali";

        Utility.Swap(ref first, ref second);

        Console.WriteLine($"{first} - {second}");

        // Test 3
        bool x = true;
        bool y = false;

        Utility.Swap(ref x, ref y);

        Console.WriteLine($"{x} - {y}");
    }
}