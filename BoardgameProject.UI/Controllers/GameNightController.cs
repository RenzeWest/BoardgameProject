using Microsoft.AspNetCore.Mvc;

namespace BoardgameProject.UI.Controllers
{
    public class GameNightController : Controller
    {
        [HttpGet]
        public IActionResult GameNightForm() => View();
    }
}
