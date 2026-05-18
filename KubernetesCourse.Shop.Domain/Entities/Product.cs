namespace KubernetesCourse.Shop.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public decimal Price { get; private set; }
    public int Stock { get; private set; }

    private Product()
    {
    }

    public Product(Guid id, string name, string description, decimal price, int stock)
    {
        if (id == Guid.Empty)
        {
            throw new ArgumentException("El producto debe tener un Id valido.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("El producto debe tener nombre.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentException("El precio debe ser mayor a cero.", nameof(price));
        }

        if (stock < 0)
        {
            throw new ArgumentException("El stock no puede ser negativo.", nameof(stock));
        }

        Id = id;
        Name = name.Trim();
        Description = description.Trim();
        Price = price;
        Stock = stock;
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(quantity));
        }

        if (quantity > Stock)
        {
            throw new InvalidOperationException($"No hay stock suficiente para {Name}.");
        }

        Stock -= quantity;
    }
}
