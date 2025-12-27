using E_Commerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_commerce_1.Controllers
{
    public class CustomerController : Controller
    {
        private readonly myContext _context;

        public CustomerController(myContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var categoryList = _context.tbl_category.ToList();
            ViewData["category"] = categoryList;
            ViewBag.checkSession = HttpContext.Session.GetString("customerSession");

            return View();
        }
        public IActionResult customerLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult customerLogin(string customer_email, string customer_password)
        {
            var customer = _context.tbl_customer
                .FirstOrDefault(c => c.customer_email == customer_email);

            if (customer != null && customer.customer_password == customer_password)
            {
                HttpContext.Session.SetString(
                    "customerSession",
                    customer.customer_id.ToString()
                );

                return RedirectToAction("Index");
            }

            ViewBag.message = "Invalid email or password.";
            return View();
        }

        public IActionResult CustomerRegistration()
        {
            return View();
        }
        [HttpPost]
        public IActionResult CustomerRegistration(Customer customer)
        {
            _context.tbl_customer.Add(customer);
            _context.SaveChanges();
            return RedirectToAction("customerLogin");
        }
        public IActionResult customerLogout()
        {
            HttpContext.Session.Remove("customerSession");
            return RedirectToAction("Index");
        }
        public IActionResult customerProfile()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("customerSession")))
            {
                return RedirectToAction("customerLogin");
            }
            else
            {
                var customerId = HttpContext.Session.GetString("customerSession");
                var row = _context.tbl_customer.Where(a => a.customer_id == int.Parse(customerId)).ToList();
                var categoryList = _context.tbl_category.ToList();
                ViewData["category"] = categoryList;
                return View(row);
            }
        }
        [HttpPost]
        public IActionResult customerProfile(Customer customer)
        {
            _context.tbl_customer.Update(customer);
            _context.SaveChanges();
            return RedirectToAction("customerProfile");
        }
        public IActionResult customerChangePassword()
        {
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("customerSession")))
            {
                return RedirectToAction("customerLogin");
            }
            else
            {
                var categoryList = _context.tbl_category.ToList();
                ViewData["category"] = categoryList;
                return View();
            }
        }
        [HttpPost]
        public IActionResult customerChangePassword(string currentPassword, string newPassword)
        {
            var customerId = HttpContext.Session.GetString("customerSession");
            var customer = _context.tbl_customer
                .FirstOrDefault(c => c.customer_id == int.Parse(customerId));
            if (customer != null && customer.customer_password == currentPassword)
            {
                customer.customer_password = newPassword;
                _context.tbl_customer.Update(customer);
                _context.SaveChanges();
                ViewBag.message = "Password changed successfully.";
            }
            else
            {
                ViewBag.message = "Current password is incorrect.";
            }
            var categoryList = _context.tbl_category.ToList();
            ViewData["category"] = categoryList;
            return View();
        }
    }
}
