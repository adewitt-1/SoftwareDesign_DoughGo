public class ExtraEspressoDecorator : IDrink
{
    private readonly IDrink _drink;

    public ExtraEspressoDecorator(IDrink drink)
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
        get => _drink.Name + " with Extra Espresso";
        set => _drink.Name = value;
    }

    public string Description
    {
        get => _drink.Description + " This drink has an extra shot of espresso.";
        set => _drink.Description = value;
    }

    public decimal Price
    {
        get => _drink.Price + 0.50m; // Adding $0.50 for extra espresso
        set => _drink.Price = value;
    }

    public string ImageUrl
    {
        get => _drink.ImageUrl;
        set => _drink.ImageUrl = value;
    }

    public int Calories
    {
        get => _drink.Calories + 5; // Assuming extra espresso adds 5 calories
        set => _drink.Calories = value;
    }

    public bool IsCaffeinated
    {
        get => true; // Extra espresso makes it caffeinated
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