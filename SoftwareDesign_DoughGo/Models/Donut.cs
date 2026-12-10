namespace SoftwareDesign_DoughGo.Models
{
    public class Donut : IFood
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ImageUrl { get; set; }
        public int Calories { get; set; }
        public bool IsVegan { get; set; }
        public bool IsServedWarm { get; set; }
        public string DonutShape { get; set; }
        public string Flavor { get; set; }
    }
}