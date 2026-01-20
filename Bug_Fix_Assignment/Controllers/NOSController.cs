using Bug_Fix_Assignment.Bal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Bug_Fix_Assignment.Controllers
{
    public class NOSController : Controller
    {

        MarksNOSBAL bal = new MarksNOSBAL();

        public ActionResult Index()
        {
            return View();
        }


        public ActionResult GetAllNOS()
        {
            var data = bal.GetMarksNOS();
            return View(data);
        }

    }
}