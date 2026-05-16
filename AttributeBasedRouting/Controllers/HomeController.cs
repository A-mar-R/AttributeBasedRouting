using Microsoft.AspNetCore.Mvc;

namespace AttributeBasedRouting.Controllers
{
    [Route("Home")]
    public class HomeController : Controller
    {
        // Attribute Routing
        [Route("")]
        [Route("Index")]
        [Route("~/")]
        //[Route("Home")]
        //[Route("Home/Index")]
        public IActionResult Index()
        {
            return View();
        }
        //[Route("Home/About")]
        [Route("About")]
        public IActionResult About()
        {
            return View();
        }
        //[Route("Home/Id/{id?}")]
        [Route("Id/{id?}")]
        public int Id(int id)
        {
            return id;
        }
    }
}
