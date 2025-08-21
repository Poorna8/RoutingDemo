using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RoutingDemo.Models;

namespace RoutingDemo.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    public IActionResult About()
    {
        ViewData["Message"] = "Your application description page.";
        //view data is used to pass data from controller to view
        //view bag is also used to pass data from controller to view
        return View();
    }

    public IActionResult Contact(string department = "General ")
    {
        ViewData["Department"] = department;
        ViewData["Message"] = "Your contactfor {department} page.";
        
        return View();
    }

}
