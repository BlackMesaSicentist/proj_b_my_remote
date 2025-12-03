using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AppMVC.Models;
using Services.Interfaces;

namespace AppMVC.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IAdminService _adminService;

    public HomeController(ILogger<HomeController> logger, IAdminService adminService)
    {
        _logger = logger;
        _adminService = adminService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<IActionResult> Overview()
    {
        var vm = new OverviewViewModel();
        var info = await _adminService.GuestInfoAsync();
        vm.CountryInfo = info.Item.Friends.Where(f => f.Country == "Denmark").ToList();
        return View(vm);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
