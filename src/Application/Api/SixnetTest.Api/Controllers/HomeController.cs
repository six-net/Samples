using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Sixnet;
using Sixnet.App;
using Sixnet.Web;

namespace SixnetTest.Api.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            if (SixnetWeb.Options?.UseSwagger ?? false)
            {
                return Redirect("/swagger");
            }
            else
            {
                return Content(SixnetApp.Current.Title);
            }
        }
    }
}
