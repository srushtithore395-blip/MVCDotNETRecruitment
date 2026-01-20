using Bug_Fix_Assignment.Bal;
using Bug_Fix_Assignment.Models;
using System.Web.Mvc;

namespace Bug_Fix_Assignment.Controllers
{
    public class LoginController : Controller
    {
        LoginBAL bal = new LoginBAL();

        
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

      
        [HttpPost]
        public ActionResult Login(UserModel model)
        {
            if (model == null)
            {
                ViewBag.Error = "Invalid input";
                return View();
            }

            var user = bal.Authenticate(model.Username, model.Password);

            if (user != null)
            {
                Session["UserId"] = user.UserId;
                return RedirectToAction("Index", "Home");

            }

            ViewBag.Error = "Invalid credentials";
            return View();
        }
    }
}
