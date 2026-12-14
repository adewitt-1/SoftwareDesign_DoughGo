public class MenuItemDecorator : IMenuItem
{
    private readonly IMenuItem _menuItem;


    // BASE LINE DECORATOR
    public MenuItemDecorator(IMenuItem menuItem)
    {
        _menuItem = menuItem;
    }

    public int Id
    {
        get => _menuItem.Id;
        set => _menuItem.Id = value;
    }

    public string Name
    {
        get => _menuItem.Name;
        set => _menuItem.Name = value;
    }

    public string Description
    {
        get => _menuItem.Description;
        set => _menuItem.Description = value;
    }

    public decimal Price
    {
        get => _menuItem.Price;
        set => _menuItem.Price = value;
    }

    public string ImageUrl
    {
        get => _menuItem.ImageUrl;
        set => _menuItem.ImageUrl = value;
    }

    public int Calories
    {
        get => _menuItem.Calories;
        set => _menuItem.Calories = value;
    }
}