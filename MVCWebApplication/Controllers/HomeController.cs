using Microsoft.AspNetCore.Mvc;
using MVCWebApplication.Models;
using System.Diagnostics;

namespace MVCWebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ExpensesDbContext _context;

        public HomeController(ILogger<HomeController> logger, ExpensesDbContext context)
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
            var allExpense = _context.Expenses.ToList();

            var totalExpenses = allExpense.Sum(x => x.Value);

            ViewBag.Expenses = totalExpenses;
            return View(allExpense);
        }

        public IActionResult CreateEditExpenses(int? id)
        {
            if (id != null)
            {
                var expenseInDb = _context.Expenses.SingleOrDefault(x => x.Id == id);
                return View (expenseInDb);
            }
            return View();
        }

        public IActionResult CreateEditExpensesForm(Expense model)
        {
            if (model.Id == 0)
            {
                _context.Expenses.Add(model);
            }
            else
            {
                _context.Expenses.Update(model);
            }
            
            _context.SaveChanges();
            return RedirectToAction("Expenses");
        }

        public IActionResult DeleteExpenses(int? id)
        {
            var expenseInDb = _context.Expenses.SingleOrDefault(x => x.Id == id);

            if (expenseInDb == null)
            {
                throw new NullReferenceException("Expense is Empty");
            }
            _context.Expenses.Remove(expenseInDb);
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
