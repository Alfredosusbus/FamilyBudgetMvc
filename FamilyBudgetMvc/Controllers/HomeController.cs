using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; 
namespace FamilyBudgetMvc.Controllers
{
    public class HomeController : Controller
    {
        
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        
        [HttpPost]
        public IActionResult Login(string userName)
        {
            if (!string.IsNullOrWhiteSpace(userName))
            {
                 
                HttpContext.Session.SetString("User", userName);

                
                return RedirectToAction("Index", "Budget");
            }

            ViewBag.Error = "¬вед≥ть ≥м'€!";
            return View();
        }

        
        public IActionResult Logout()
        {
            
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}