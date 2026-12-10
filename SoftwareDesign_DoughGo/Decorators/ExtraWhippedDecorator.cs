public class ExtraWhippedDecorator : IDrink
{
    private readonly IDrink _drink;

    public ExtraWhippedDecorator(IDrink drink)
    {
        _drink = drink;
    }

    public int Id
    {
        get => _drink.Id;
        set => _drink.Id = value;
    }

    public string Name
    {
        get => _drink.Name + " with Extra Whipped Cream";
        set => _drink.Name = value;
    }

    public string Description
    {
        get => _drink.Description + " topped with extra whipped cream.";
        set => _drink.Description = value;
    }

    public decimal Price
    {
        get => _drink.Price + 0.50m; // Adding extra cost for whipped cream
        set => _drink.Price = value;
    }

    public string ImageUrl
    {
        get => _drink.ImageUrl;
        set => _drink.ImageUrl = value;
    }

    public int Calories
    {
        get => _drink.Calories + 100; // Adding calories for whipped cream
        set => _drink.Calories = value;
    }

    public bool IsCaffeinated
    {
        get => _drink.IsCaffeinated;
        set => _drink.IsCaffeinated = value;
    }

    public bool IsIced
    {
        get => _drink.IsIced;
        set => _drink.IsIced = value;
    }

    public string Size
    {
        get => _drink.Size;
        set => _drink.Size = value;
    }

    public string MilkOption
    {
        get => _drink.MilkOption;
        set => _drink.MilkOption = value;
    }

    public string AddedFlavor
    {
        get => _drink.AddedFlavor;
        set => _drink.AddedFlavor = value;
    }
}