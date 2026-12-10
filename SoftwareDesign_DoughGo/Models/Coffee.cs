namespace SoftwareDesign_DoughGo.Models;

public class Coffee : IDrink
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string ImageUrl { get; set; }
    public int Calories { get; set; }
    public bool IsCaffeinated { get; set; }
    public bool IsIced { get; set; }
    public string Size { get; set; }
    public string MilkOption { get; set; }
    public string AddedFlavor { get; set; }
}