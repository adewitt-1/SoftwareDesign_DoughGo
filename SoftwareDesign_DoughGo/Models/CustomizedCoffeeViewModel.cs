namespace SoftwareDesign_DoughGo.Models
{
    public class CustomizedCoffeeViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public int Calories { get; set; }
        public string Size { get; set; }
        public string MilkOption { get; set; }
        public bool ExtraEspresso { get; set; }
        public bool ExtraWhipped { get; set; }
        public bool AddDrizzle { get; set; }
        public bool AddSprinkles { get; set; }
    }
}