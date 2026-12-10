public interface IDrink : IMenuItem
{
    bool IsCaffeinated { get; set; }
    bool IsIced { get; set; }
    string Size { get; set; }
    string MilkOption { get; set; }
    string AddedFlavor { get; set; }
}