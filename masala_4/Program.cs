class Inventory<T>
{
    private readonly List<T>_items = [];
    public int Count => _items.Count();
    public bool IsEmpty => _items.Count == 0? true: false;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (_items.Contains(item))
        {
            throw new InvalidOperationException("Item is already in the list!");
        }
        _items.Add(item);
    }

    public bool Remove(T item)
    {
        if (_items.Contains(item))
        {
            _items.Remove(item);
            return true;
        }
        return false;
    }

    public bool Contains(T item)
    {
        return _items.Contains(item);
    }

    public T GetByIndex(int index)
    {
        if(index >= 0 && index < _items.Count)
        {
            return _items[index];
        }
        throw new ArgumentOutOfRangeException(nameof(index),"Index ouf of range!");
    }

    public List<T> GetAll()
    {
        List<T> copy = [.. _items];
        return copy;
    }

    public void Clear()
    {
        _items.Clear();
    }
    public void DisplayAll()
    {
        foreach(T item in _items)
        {
            Console.WriteLine(item);
        }
    }
}

class Program
{
    static void Main()
    {
        Inventory<string> fruits = new();

        fruits.Add("Apple");
        fruits.Add("Banana");
        fruits.Add("Orange");

        fruits.DisplayAll();

        Console.WriteLine(fruits.Count);
        Console.WriteLine(fruits.IsEmpty);
        Console.WriteLine(fruits.Contains("Apple"));
        Console.WriteLine(fruits.GetByIndex(1));

        fruits.Remove("Apple");

        Console.WriteLine(fruits.Count);

        // Encapsulation test
        List<string> copy = fruits.GetAll();
        copy.Clear();

        Console.WriteLine(fruits.Count);

        // Integer test
        Inventory<int> numbers = new();

        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        numbers.DisplayAll();

        numbers.Clear();

        Console.WriteLine(numbers.IsEmpty);
    }
}