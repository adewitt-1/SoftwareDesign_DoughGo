using System.Collections.Generic;

namespace SoftwareDesign_DoughGo.Models
{
    // HOLDS LIST OF COFFEE & DONUTS TOGETHER
    public class MenuViewModel
    {
        public List<Donut> Donuts { get; set; }
        public List<Coffee> Coffees { get; set; }
    }
}