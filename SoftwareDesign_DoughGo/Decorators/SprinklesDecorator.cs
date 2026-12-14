public class SprinklesDecorator : IMenuItem
{
    private readonly IMenuItem _menuItem;


    // AVAILABLE FOR DONUTS & COFFEE; UPDATES PRICE & CALORIES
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
        get { return _menuItem.Name; }
        set { _menuItem.Name = value; }
    }

    public string Description
    {
        get { return _menuItem.Description; }
        set { _menuItem.Description = value; }
    }

    public decimal Price
    {
        get { return _menuItem.Price + 0.25m; } 
        set { _menuItem.Price = value; }
    }

    public string ImageUrl
    {
        get { return _menuItem.ImageUrl; }
        set { _menuItem.ImageUrl = value; }
    }

    public int Calories
    {
        get { return _menuItem.Calories + 50; } 
        set { _menuItem.Calories = value; }
    }
}