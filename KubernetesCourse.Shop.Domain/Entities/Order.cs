namespace KubernetesCourse.Shop.Domain.Entities;

public class Order
{
    public Guid Id { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string CustomerName { get; private set; } = string.Empty;
    public List<OrderItem> Items { get; private set; } = [];
    public decimal Total { get; private set; }

    private Order()
    {
    }

    public Order(string customerName)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("El nombre del cliente es requerido.", nameof(customerName));
        }

        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        CustomerName = customerName.Trim();
    }

    public void AddItem(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        product.DecreaseStock(quantity);
        Items.Add(OrderItem.FromProduct(product, quantity));
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        Total = Items.Sum(item => item.Subtotal);
    }
}
