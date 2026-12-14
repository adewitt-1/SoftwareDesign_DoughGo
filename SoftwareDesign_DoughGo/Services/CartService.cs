public class CartService
{
    private readonly List<IMenuItem> _cartItems;


    // BASE LINE SERVICE OPERATIONS
    public CartService()
    {
        _cartItems = new List<IMenuItem>();
    }

    public List<IMenuItem> GetCartItems()
    {
        return _cartItems;
    }

    public void AddToCart(IMenuItem menuItem)
    {
        _cartItems.Add(menuItem);
    }

    public void RemoveFromCart(IMenuItem menuItem)
    {
        _cartItems.Remove(menuItem);
    }
}