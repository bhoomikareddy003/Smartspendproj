using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Smartspendproj.Models;

namespace Smartspendproj.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly SmartspendDBContext _context;

        public HomeController(ILogger<HomeController> logger, SmartspendDBContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Expenses()
        {
            var allExpenses= _context.Expenses.ToList();
            var totalExpenses = allExpenses.Sum(x => x.Value);

            ViewBag.Expenses =totalExpenses;
            return View(allExpenses);
        }
        public IActionResult CreateEditExpense(int? id)
        {
            if(id!= null)
            {
                //load an element
                var expensesInDb = _context.Expenses.SingleOrDefault(x => x.Id == id);
                return View(expensesInDb);
            }
        
            return View();
        }
        public IActionResult DeleteExpense(int id)
        {
            var expensesInDb = _context.Expenses.SingleOrDefault(x => x.Id == id);
            _context.Expenses.Remove(expensesInDb);
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }

        public IActionResult CreateEditEdxpenseForm(Expenses model)
        {
            if(model.Id==0)
            {
                //create
                _context.Expenses.Add(model);
            }
            else
            {
                //edit
                _context.Expenses.Update(model);
            }


                _context.SaveChanges();
            return RedirectToAction("Expenses");
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
