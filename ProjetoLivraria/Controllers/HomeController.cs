using Microsoft.AspNetCore.Mvc;
using ProjetoLivraria.Models;
using System.Diagnostics;

namespace ProjetoLivraria.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.NomeUsuario = User.Identity?.IsAuthenticated == true ? User.Identity.Name : null;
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
    }
}
