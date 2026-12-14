// FOR ALL MENU ITEMS

public interface IMenuItem
{
    int Id { get; set; }
    string Name { get; set; }
    string Description { get; set; }
    decimal Price { get; set; }
    string ImageUrl { get; set; }
    int Calories { get; set; }
}