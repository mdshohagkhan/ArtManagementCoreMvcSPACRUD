using Microsoft.AspNetCore.Mvc;

namespace ArtManagementCoreMvcSPACRUD.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
