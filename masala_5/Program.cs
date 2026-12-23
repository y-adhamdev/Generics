
class Product : IEntity
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; }
    public Product(int id, string name, decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty!", nameof(name));
        }
        Id = id;
        Name = name.Trim();
        Price = price;
    }
}

class User : IEntity
{
    public int Id { get; }
    public string FullName { get; }
    public string Email { get; }

    public User(int id, string name, string email)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty!", nameof(name));
        }
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email cannot be empty!", nameof(email));
        }

        Id = id;
        FullName = name.Trim();
        Email = email.Trim();
    }

}

class Repository<T> where T : class, IEntity
{
    private readonly List<T> _items = [];
    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (Exists(item.Id))
        {
            throw new InvalidOperationException("This item is already in the list!");
        }
        _items.Add(item);
    }

    public T? GetById(int id) => _items.Find(i => i.Id == id);
    public List<T> GetAll() => [.. _items];
    public bool RemoveById(int id)
    {
        int index = _items.FindIndex(i => i.Id == id);
        if (index == -1)
        {
            return false;
        }

        _items.RemoveAt(index);
        return true;
    }
    public bool Exists(int id) => _items.Exists(i => i.Id == id);
    public bool Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        int index = _items.FindIndex(i => i.Id == item.Id);
        if (index == -1)
        {
            return false;
        }
        _items[index] = item;
        return true;
    }
    public void Clear() => _items.Clear();
}

class Program
{
    static void Main()
    {
        Repository<Product> products = new();

        products.Add(new Product(10, "Laptop", 1200m));
        products.Add(new Product(50, "Mouse", 25m));
        products.Add(new Product(100, "Keyboard", 70m));

        Console.WriteLine(products.GetById(50)?.Name);

        products.RemoveById(10);

        Console.WriteLine(products.GetById(50)?.Name);

        products.Update(new Product(50, "Mouse", 100m));

        Console.WriteLine(products.GetById(50)?.Price);

        Console.WriteLine(products.GetById(999) == null);

        Console.WriteLine(products.Update(new Product(999, "Phone", 500m)));
    }
}