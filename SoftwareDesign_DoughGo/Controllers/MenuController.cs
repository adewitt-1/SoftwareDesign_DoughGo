using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SoftwareDesign_DoughGo.Models;
using SoftwareDesign_DoughGo.Services;

namespace SoftwareDesign_DoughGo.Controllers;

public class MenuController : Controller
{
    private readonly MenuService _menuService;

    public MenuController(MenuService menuService)
    {
        _menuService = menuService;
    }

    public IActionResult Index()
    {
        var menu = _menuService.GetMenu();
        return View(menu);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
