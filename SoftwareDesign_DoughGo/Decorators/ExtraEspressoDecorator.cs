public class ExtraEspressoDecorator : IDrink
{
    private readonly IDrink _drink;


    // COFFEE CUSTOMIZATION; UPDATES PRICE & CALORIES
    // SETS CAFFEINATED TO TRUE (ESPRESSO)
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
        get => _drink.Name;
        set => _drink.Name = value;
    }

    public string Description
    {
        get => _drink.Description;
        set => _drink.Description = value;
    }

    public decimal Price
    {
        get => _drink.Price + 0.50m;
        set => _drink.Price = value;
    }

    public string ImageUrl
    {
        get => _drink.ImageUrl;
        set => _drink.ImageUrl = value;
    }

    public int Calories
    {
        get => _drink.Calories + 5; 
        set => _drink.Calories = value;
    }

    public bool IsCaffeinated
    {
        get => true; 
        set => _drink.IsCaffeinated = value;
    }

    public bool IsIced
    {
        get => _drink.IsIced;
        set => _drink.IsIced = value;
    }

    public string AddedFlavor
    {
        get => _drink.AddedFlavor;
        set => _drink.AddedFlavor = value;
    }
}