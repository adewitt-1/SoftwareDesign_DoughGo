public interface IFood : IMenuItem
{
    bool IsVegan { get; set; }
    bool IsServedWarm { get; set; }
    string DonutShape { get; set; }
    string Flavor { get; set; }
}