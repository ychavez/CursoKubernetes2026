namespace KubernetesCourse.Shop.Domain.Entities;

public class OrderItem
{
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public int Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }
    public decimal Subtotal { get; private set; }

    private OrderItem()
    {
    }

    private OrderItem(Guid productId, string productName, int quantity, decimal unitPrice)
    {
        if (productId == Guid.Empty)
        {
            throw new ArgumentException("El producto del item es requerido.", nameof(productId));
        }

        if (string.IsNullOrWhiteSpace(productName))
        {
            throw new ArgumentException("El nombre del producto es requerido.", nameof(productName));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException("La cantidad debe ser mayor a cero.", nameof(quantity));
        }

        if (unitPrice <= 0)
        {
            throw new ArgumentException("El precio unitario debe ser mayor a cero.", nameof(unitPrice));
        }

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductName = productName.Trim();
        Quantity = quantity;
        UnitPrice = unitPrice;
        Subtotal = quantity * unitPrice;
    }

    public static OrderItem FromProduct(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        return new OrderItem(product.Id, product.Name, quantity, product.Price);
    }
}
