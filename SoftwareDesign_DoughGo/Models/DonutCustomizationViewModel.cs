
namespace SoftwareDesign_DoughGo.Models
{
    // HOLDS DONUT CUSTOMIZATION OPTIONS
    // WILL RECEIVE FROM CUSTOMIZATION FORM
    public class DonutCustomizationViewModel
    {
        public int DonutId { get; set; }

        public bool AddDrizzle { get; set; }
        public bool AddSprinkles { get; set; }
    }
}
