using ecommerceAuth.Models;

namespace ecommerceAuth.Services;

public class CartService
{
    private readonly List<CartItem> _items = new();

    public IReadOnlyList<CartItem> Items => _items;

    public void Add(Product product)
    {
        var item = _items.FirstOrDefault(i => i.Product.Id == product.Id);

        if (item is null)
        {
            _items.Add(new CartItem
            {
                Product = product,
                Quantity = 1
            });
        }
        else
        {
            item.Quantity++;
        }
    }

    public decimal Total =>
    _items.Sum(i => i.Product.Price * i.Quantity);

    public int ItemCount =>
    _items.Sum(i => i.Quantity);

    public void Clear()
{
    _items.Clear();
}
}