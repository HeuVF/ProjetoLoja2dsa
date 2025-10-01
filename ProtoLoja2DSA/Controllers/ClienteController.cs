using Microsoft.AspNetCore.Mvc;

namespace ProtoLoja2DSA.Controllers
{
    public class ClienteController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
