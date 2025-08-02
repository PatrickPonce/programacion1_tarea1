using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using programacion1_tarea1.Models;

namespace programacion1_tarea1.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }
    public IActionResult Index()
    {
        return View(new Jugador());
    }
    
    [HttpPost]
    public IActionResult Index(Jugador jugador)
    {
        if (ModelState.IsValid)
        {
            ViewBag.MensajeExito = $"GRACIAS {jugador.Nombre} POR HABERTE REGISTRADO A NUESTRO JUEGO DE LOL";
        }
        
        return View(jugador); 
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
}