using Microsoft.AspNetCore.Mvc;

namespace AppWebBiblioteca.Controllers
{
    public class UsersController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Muestra el Front de Autenticacion
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public IActionResult Login()
        {

            return View();
        }


    }//Cierre Controller
}//Cierre Namespace
