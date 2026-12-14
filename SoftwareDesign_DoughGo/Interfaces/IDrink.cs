// ONLY DRINK MENU ITEMS

public interface IDrink : IMenuItem
{
    bool IsCaffeinated { get; set; }
    bool IsIced { get; set; }
    string AddedFlavor { get; set; }
}