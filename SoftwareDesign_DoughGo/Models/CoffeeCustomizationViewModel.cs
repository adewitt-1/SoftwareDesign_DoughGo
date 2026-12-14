namespace SoftwareDesign_DoughGo.Models
{
    // HOLDS COFFEE CUSTOMIZATION OPTIONS
    // WILL RECEIVE FROM CUSTOMIZATION FORM
    public class CoffeeCustomizationViewModel
    {
        public int CoffeeId { get; set; }

        public string Size { get; set; } = "Medium";
        public string MilkOption { get; set; } = "Whole";

        public bool ExtraEspresso { get; set; }
        public bool ExtraWhipped { get; set; }

        public bool AddDrizzle { get; set; }
        public bool AddSprinkles { get; set; }
    }
}