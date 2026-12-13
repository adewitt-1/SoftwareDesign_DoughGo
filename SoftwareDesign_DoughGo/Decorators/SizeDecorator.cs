public class SizeDecorator : IDrink
{
    private IDrink coffee;
    private string size;

    public SizeDecorator(IDrink drink, string size)
    {
        this.coffee = drink;
        this.size = size;
    }

    public int Id
    {
        get => coffee.Id;
        set => coffee.Id = value;
    }

    public string Name
    {
        get => " (" + size + ") " + coffee.Name;
        set => coffee.Name = value;
    }

    public string Description
    {
        get => coffee.Description;
        set => coffee.Description = value;
    }

    public decimal Price
    {
        get => coffee.Price + GetSizePrice();
        set => coffee.Price = value;
    }

    public string ImageUrl
    {
        get => coffee.ImageUrl;
        set => coffee.ImageUrl = value;
    }

    public int Calories
    {
        get => coffee.Calories + GetSizeCalories();
        set => coffee.Calories = value;
    }

    public bool IsCaffeinated
    {
        get => coffee.IsCaffeinated;
        set => coffee.IsCaffeinated = value;
    }

    public bool IsIced
    {
        get => coffee.IsIced;
        set => coffee.IsIced = value;
    }

    public string AddedFlavor
    {
        get => coffee.AddedFlavor;
        set => coffee.AddedFlavor = value;
    }

    private decimal GetSizePrice()
    {
        switch (size.ToLower())
        {
            case "small":
                return -0.50m; 
            case "medium":
                return 0.00m; 
            case "large":
                return 0.50m; 
            default:
                return 0.00m; 
        }
    }

    private int GetSizeCalories()
    {
        switch (size.ToLower())
        {
            case "small":
                return 0;
            case "medium":
                return 50;
            case "large":
                return 100;
            default:
                return 0;
        }
    }
}