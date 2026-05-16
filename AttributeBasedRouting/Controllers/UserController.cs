using Microsoft.AspNetCore.Mvc;

namespace AttributeBasedRouting.Controllers
{
    public class UserController : Controller
    {
        
        [Route("User")]
        [Route("User/Index")]
        public IActionResult Index()
        {
            return View();
        }
    }
}
