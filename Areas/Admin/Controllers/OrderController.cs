using _24DH110161_LTW.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace _24DH110161_LTW.Areas.Admin.Controllers
{
    public class OrderController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        public ActionResult Index()
        {
            var orders = db.Orders.Include("Customer");
            return View(orders.ToList());
        }

        public ActionResult Detail(int id)
        {
            var order = db.Orders
                          .Include("Customer")
                          .Include("OrderDetails.Product")
                          .FirstOrDefault(o => o.OrderID == id);

            if (order == null)
                return HttpNotFound();

            return View(order);
        }
    }
}