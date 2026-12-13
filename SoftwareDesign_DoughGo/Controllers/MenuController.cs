using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
    public IActionResult CustomizeCoffee(CoffeeCustomizationViewModel model)
    {
        var originalCoffee = _context.Coffees
            .AsNoTracking()
            .FirstOrDefault(c => c.Id == model.CoffeeId);

        if (originalCoffee == null)
            return NotFound();

        // COPY
        IDrink coffee = new Coffee
        {
            Id = originalCoffee.Id,
            Name = originalCoffee.Name,
            Description = originalCoffee.Description,
            Price = originalCoffee.Price,
            ImageUrl = originalCoffee.ImageUrl,
            Calories = originalCoffee.Calories,
            IsCaffeinated = originalCoffee.IsCaffeinated,
            IsIced = originalCoffee.IsIced,
            AddedFlavor = originalCoffee.AddedFlavor
        };


        // COFFEE DECORATORS
        IDrink customizedCoffee = new SizeDecorator(coffee, model.Size);

        customizedCoffee = new MilkOptionDecorator(
            customizedCoffee, model.MilkOption);

        if (model.ExtraEspresso)
            customizedCoffee = new ExtraEspressoDecorator(customizedCoffee);

        if (model.ExtraWhipped)
            customizedCoffee = new ExtraWhippedDecorator(customizedCoffee);


        // SPECIAL DECORATORS (Both donuts and coffee)
        IMenuItem customizedItem = customizedCoffee;

        if (model.AddDrizzle)
            customizedItem = new DrizzleDecorator(customizedItem);

        if (model.AddSprinkles)
            customizedItem = new SprinklesDecorator(customizedItem);


        // VIEW MODEL
        var result = new CustomizedCoffeeViewModel
        {
            Name = customizedItem.Name,
            Description = customizedItem.Description,
            Price = customizedItem.Price,
            Calories = customizedCoffee.Calories,

            Size = model.Size,
            MilkOption = model.MilkOption,
            ExtraEspresso = model.ExtraEspresso,
            ExtraWhipped = model.ExtraWhipped,

            AddDrizzle = model.AddDrizzle,
            AddSprinkles = model.AddSprinkles
        };

        return View("CustomizedCoffee", result);
    }


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
