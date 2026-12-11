using SoftwareDesign_DoughGo.Data;
using SoftwareDesign_DoughGo.Models;

namespace SoftwareDesign_DoughGo.Services
{
    public class MenuService
    {
        private readonly ApplicationDbContext _context;

        public MenuService(ApplicationDbContext context)
        {
            _context = context;
        }

        public MenuViewModel GetMenu()
        {
            return new MenuViewModel
            {
                Donuts = _context.Donuts.ToList(),
                Coffees = _context.Coffees.ToList()
            };
        }
    }
}