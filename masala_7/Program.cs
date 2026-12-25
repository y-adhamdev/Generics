using System.Diagnostics.CodeAnalysis;

class Book : IEntity, IPriceable
{
    public int Id { get; }
    public string Title { get; }
    public string Author { get; }
    public decimal Price { get; }

    public Book(int id, string title, string author, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannot be empty!", nameof(title));
        }
        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Author cannot be empty!", nameof(author));
        }
        Id = id;
        Title = title;
        Author = author;
        Price = price;
    }
}

class Laptop : IEntity, IPriceable
{
    public int Id { get; }
    public string Brand { get; }
    public string Model { get; }
    public decimal Price { get; }

    public Laptop(int id, string brand, string model, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegative(price);

        if (string.IsNullOrWhiteSpace(brand))
        {
            throw new ArgumentException("Brand name cannot be empty!", nameof(brand));
        }
        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ArgumentException("Model cannot be empty!", nameof(model));
        }
        Id = id;
        Brand = brand;
        Model = model;
        Price = price;
    }
}

interface IInventory<T> where T: class, IEntity, IPriceable
{
    int Count {get;}
    void Add(T item);
    T? GetById(int id);
    List<T> GetAll();
    bool RemoveById(int id);
    bool Update(T item);
    bool Exists(int id);
    void Clear();
}


class ListInventory<T> : IInventory<T> where T:class, IEntity, IPriceable
{
    private readonly List<T> _items = [];
    public int Count => _items.Count;
    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Exists(item.Id))
        {
            throw new InvalidOperationException("This ID is already in the list!");
        }
        _items.Add(item);

    }
    public T? GetById(int id) => _items.Find(i => i.Id == id);
    public List<T> GetAll() => [.. _items];

    private int GetIndexByID(int id)
    {
        return _items.FindIndex(i => i.Id == id);
    }
    public bool RemoveById(int id)
    {
        int index = GetIndexByID(id);

        if (index == -1)
        {
            return false;
        }
        _items.RemoveAt(index);
        return true;
    }

    public bool Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        int index = GetIndexByID(item.Id);
        if (index == -1)
        {
            return false;
        }
        _items[index] = item;
        return true;
    }

    public bool Exists(int id)
    {
        return _items.Exists(i => i.Id == id);
    }
    public void Clear()
    {
        _items.Clear();
    }
}


class DictionaryInventory<T> : IInventory<T> where T: class, IEntity, IPriceable
{
    private readonly Dictionary<int, T> _items = [];
    public int Count => _items.Count;
    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Exists(item.Id))
        {
            throw new InvalidOperationException("This ID is already in the list!");
        }
        _items.Add(item.Id, item);
    }
    public T? GetById(int id)
    {
        _items.TryGetValue(id, out T? result);
        return result;   
    }
    public List<T> GetAll() => [.. _items.Values];

    public bool RemoveById(int id) => _items.Remove(id);

    public bool Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Exists(item.Id))
        {
            _items[item.Id] = item;
            return true;
        }
        return false;
    }

    public bool Exists(int id)
    {
        return _items.ContainsKey(id);
    }
    public void Clear()
    {
        _items.Clear();
    }
}

static class InventoryCalculator
{
    public static decimal CalculateTotalPrice<T>(IInventory<T> items) where T:class, IEntity, IPriceable
    {
        decimal total = 0;
        foreach(T item in items.GetAll())
        {
            total += item.Price;
        }
        return total;
    }
}
 

class Program
{
    static void Main()
    {
        Laptop laptop1 = new Laptop(101, "HP", "DXDDDDDX", 1500m);
        Laptop laptop2 = new Laptop(102, "HP", "DXDDDDDX", 1500m);
        Laptop laptop3 = new Laptop(103, "HP", "DXDDDDDX", 1500m);
        
        Book book1 = new(101, "O'tgan kunlar", "O'kir Hoshimov", 1500m);
        Book book2 = new(102, "O'tgan kunlar", "O'kir Hoshimov", 1500m);
        Book book3 = new(103, "O'tgan kunlar", "O'kir Hoshimov", 1000m);

        ListInventory<Laptop> listInventory = new();
        listInventory.Add(laptop1);
        listInventory.Add(laptop2);
        listInventory.Add(laptop3);

        DictionaryInventory<Book> dictionaryInventory = new();
        dictionaryInventory.Add(book1);
        dictionaryInventory.Add(book2);
        dictionaryInventory.Add(book3);

    }
}

