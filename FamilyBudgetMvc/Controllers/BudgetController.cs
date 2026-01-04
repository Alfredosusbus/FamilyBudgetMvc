using FamilyBudgetMvc.Models;
using FamilyBudgetMvc.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http; 
using System.Linq;

namespace FamilyBudgetMvc.Controllers
{
    public class BudgetController : Controller
    {
        private readonly BudgetAiService _aiService;

        public BudgetController(BudgetAiService aiService)
        {
            _aiService = aiService;
        }

       
        private bool IsAuthorized()
        {
           
            return !string.IsNullOrEmpty(HttpContext.Session.GetString("User"));
        }

        public IActionResult Index()
        {
            
            if (!IsAuthorized()) return RedirectToAction("Login", "Home");

           
            ViewBag.UserName = HttpContext.Session.GetString("User");

            var data = FakeDb.Transactions.OrderByDescending(x => x.Date).ToList();
            return View(data);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Home");
            return View();
        }

        [HttpPost]
        public IActionResult Create(Transaction transaction)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Home");

            if (ModelState.IsValid)
            {
                transaction.AiVerdict = _aiService.Predict(transaction.Description);
                FakeDb.Add(transaction);
                return RedirectToAction("Index");
            }
            return View(transaction);
        }

        public IActionResult Delete(int id)
        {
            if (!IsAuthorized()) return RedirectToAction("Login", "Home");

            FakeDb.Delete(id);
            return RedirectToAction("Index");
        }
    }
}