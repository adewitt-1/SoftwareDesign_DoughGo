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

    // USES MENU SERVICE TO GATHER DONUTS & COFFEES
    public MenuController(
        MenuService menuService,
        ApplicationDbContext context)
    {
        _menuService = menuService;
        _context = context;
    }

    // PASSES MENU VIEW MODEL RESULTS TO VIEW FOR DISPLAY
    public IActionResult Index()
    {
        var menu = _menuService.GetMenu();
        return View(menu);
    }

    
    // GATHERS COFFEE CUSTOMIZATIONS THROUGH VIEW MODEL
    // COPIES ITEM, APPLIES DECORATORS, NEW VIEW MODEL, SEND TO VIEW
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


    // GATHERS DONUT CUSTOMIZATIONS THROUGH VIEW MODEL
    // COPIES ITEM, APPLIES DECORATORS, NEW VIEW MODEL, SEND TO VIEW
    [HttpPost]
    public IActionResult CustomizeDonut(DonutCustomizationViewModel model)
    {
        var originalDonut = _context.Donuts
            .AsNoTracking()
            .FirstOrDefault(d => d.Id == model.DonutId);

        if (originalDonut == null)
            return NotFound();

        // COPY
        IFood donut = new Donut
        {
            Id = originalDonut.Id,
            Name = originalDonut.Name,
            Description = originalDonut.Description,
            Price = originalDonut.Price,
            ImageUrl = originalDonut.ImageUrl,
            Calories = originalDonut.Calories,
            IsVegan = originalDonut.IsVegan,
            IsServedWarm = originalDonut.IsServedWarm,
            DonutShape = originalDonut.DonutShape
        };


        // DECORATORS
        IMenuItem customizedDonut = donut;

        if (model.AddDrizzle)
            customizedDonut = new DrizzleDecorator(customizedDonut);

        if (model.AddSprinkles)
            customizedDonut = new SprinklesDecorator(customizedDonut);


        // VIEW MODEL
        var result = new CustomizedDonutViewModel
        {
            Name = customizedDonut.Name,
            Description = customizedDonut.Description,
            Price = customizedDonut.Price,

            Calories = donut.Calories,
            IsVegan = donut.IsVegan,
            IsServedWarm = donut.IsServedWarm,
            DonutShape = donut.DonutShape,

            AddDrizzle = model.AddDrizzle,
            AddSprinkles = model.AddSprinkles
        };

        return View("CustomizedDonut", result);
    }



    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
