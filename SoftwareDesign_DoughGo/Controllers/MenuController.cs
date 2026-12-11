using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SoftwareDesign_DoughGo.Models;

namespace SoftwareDesign_DoughGo.Controllers;

public class MenuController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
