public class MilkOptionDecorator : IDrink
{
    private IDrink drink;
    private string milkOption;


    // COFFEE CUSTOMIZATION; UPDATES PRICE & CALORIES
    // ALLOWS PARAMETER & CALCULATES FROM IT
    public MilkOptionDecorator(IDrink drink, string milkOption)
    {
        this.drink = drink;
        this.milkOption = milkOption;
    }

    public int Id
    {
        get => drink.Id;
        set => drink.Id = value;
    }

    public string Name
    {
        get => drink.Name;
        set => drink.Name = value;
    }

    public string Description
    {
        get => drink.Description;
        set => drink.Description = value;
    }

    public decimal Price
    {
        get => drink.Price + GetMilkOptionPrice();
        set => drink.Price = value;
    }

    public string ImageUrl
    {
        get => drink.ImageUrl;
        set => drink.ImageUrl = value;
    }

    public int Calories
    {
        get => drink.Calories + GetMilkOptionCalories();
        set => drink.Calories = value;
    }

    public bool IsCaffeinated
    {
        get => drink.IsCaffeinated;
        set => drink.IsCaffeinated = value;
    }

    public bool IsIced
    {
        get => drink.IsIced;
        set => drink.IsIced = value;
    }

    public string AddedFlavor
    {
        get => drink.AddedFlavor;
        set => drink.AddedFlavor = value;
    }


    // UPDATES PRICE BASED ON PARAMETER
    private decimal GetMilkOptionPrice()
    {
        switch (milkOption)
        {
            case "Whole":
                return 0.00m;
            case "Skim":
                return 0.00m;
            case "Soy":
                return 0.50m;
            case "Almond":
                return 0.50m;
            default:
                return 0.00m;
        }
    }


    // UPDATES CALORIES BASED ON PARAMETER
    private int GetMilkOptionCalories()
    {
        switch (milkOption)
        {
            case "Whole":
                return 150;
            case "Skim":
                return 50;
            case "Soy":
                return 100;
            case "Almond":
                return 120;
            default:
                return 0;
        }
    }
}