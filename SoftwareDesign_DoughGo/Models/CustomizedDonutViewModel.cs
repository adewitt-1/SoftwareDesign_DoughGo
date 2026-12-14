
namespace SoftwareDesign_DoughGo.Models
{
    // HOLDS FINALIZED CUSTOMIZATION INFORMATION
    public class CustomizedDonutViewModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Calories { get; set; }

        public bool IsVegan { get; set; }
        public bool IsServedWarm { get; set; }
        public string DonutShape { get; set; }

        public bool AddDrizzle { get; set; }
        public bool AddSprinkles { get; set; }
    }
}
