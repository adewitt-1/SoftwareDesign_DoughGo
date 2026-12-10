public class SprinklesDecorator : IMenuItem
{
    private readonly IMenuItem _menuItem;

    public SprinklesDecorator(IMenuItem menuItem)
    {
        _menuItem = menuItem;
    }

    public int Id
    {
        get { return _menuItem.Id; }
        set { _menuItem.Id = value; }
    }

    public string Name
    {
        get { return _menuItem.Name + " with Sprinkles"; }
        set { _menuItem.Name = value; }
    }

    public string Description
    {
        get { return _menuItem.Description + " Topped with colorful sprinkles."; }
        set { _menuItem.Description = value; }
    }

    public decimal Price
    {
        get { return _menuItem.Price + 0.50m; } // Adding a fixed price for sprinkles
        set { _menuItem.Price = value; }
    }

    public string ImageUrl
    {
        get { return _menuItem.ImageUrl; }
        set { _menuItem.ImageUrl = value; }
    }

    public int Calories
    {
        get { return _menuItem.Calories + 50; } // Adding calories for sprinkles
        set { _menuItem.Calories = value; }
    }
}