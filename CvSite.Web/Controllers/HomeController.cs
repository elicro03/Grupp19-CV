using System.Diagnostics;
using CvSite.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CvSite.Web.Controllers;

public class HomeController : Controller
{
    /// <summary>
    /// Startsidan. Ska visa ett urval av CV:n och det senaste projektet (G-krav 1).
    /// </summary>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>Vänlig felsida som visas när ett oväntat fel inträffar.</summary>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    /// <summary>Visar en egen sida för HTTP-fel, t.ex. 404 och 403.</summary>
    [Route("Home/StatusCode/{code:int}")]
    public new IActionResult StatusCode(int code)
    {
        var model = new StatusCodeViewModel
        {
            Code = code,
            Message = code switch
            {
                404 => "Sidan du letar efter finns inte.",
                403 => "Du har inte behörighet att se den här sidan.",
                401 => "Du måste logga in för att se den här sidan.",
                _ => "Något gick fel med din förfrågan."
            }
        };

        Response.StatusCode = code;
        return View(model);
    }
}
