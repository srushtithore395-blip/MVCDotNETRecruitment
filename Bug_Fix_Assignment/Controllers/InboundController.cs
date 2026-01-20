using Bug_Fix_Assignment.Bal;
using Bug_Fix_Assignment.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Bug_Fix_Assignment.Controllers
{
    public class InboundController : Controller
    {

        InboundBAL bal = new InboundBAL();

        // LIST PAGE
        public ActionResult Index()
        {
            var data = bal.GetInboundList();
            return View(data);
        }


        // EDIT - GET
        [HttpGet]
        public ActionResult Edit(int id)
        {
            var model = bal.GetInboundById(id);

            if (model == null)
                return HttpNotFound();

            return View(model);
        }

        // EDIT - POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(InboundModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            bool result = bal.UpdateInbound(model);

            if (result)
            {
                TempData["Success"] = "Inbound updated successfully.";
                return RedirectToAction("Index");
            }

            ViewBag.Error = "Update failed.";
            return View(model);
        }

    }
}

