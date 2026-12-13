using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SoftwareDesign_DoughGo.Models;
using SoftwareDesign_DoughGo.Services;
using SoftwareDesign_DoughGo.Data;

namespace SoftwareDesign_DoughGo.Controllers;

public class MenuController : Controller
{
    private readonly MenuService _menuService;

    private readonly ApplicationDbContext _context;

    public MenuController(
        MenuService menuService,
        ApplicationDbContext context)
    {
        _menuService = menuService;
        _context = context;
    }

    public IActionResult Index()
    {
        var menu = _menuService.GetMenu();
        return View(menu);
    }

    [HttpPost]
    public IActionResult CustomizeCoffee(
        CoffeeCustomizationViewModel model)
    {
        var coffee = _context.Coffees
            .FirstOrDefault(c => c.Id == model.CoffeeId);

        if (coffee == null)
            return NotFound();

        IDrink customizedCoffee = coffee;

        customizedCoffee = new SizeDecorator(
            customizedCoffee, model.Size);

        customizedCoffee = new MilkOptionDecorator(
            customizedCoffee, model.MilkOption);

        if (model.ExtraEspresso)
        {
            customizedCoffee = new ExtraEspressoDecorator(
                customizedCoffee);
        }

        if (model.ExtraWhipped)
        {
            customizedCoffee = new ExtraWhippedDecorator(
                customizedCoffee);
        }

        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
