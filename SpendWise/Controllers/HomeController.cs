using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SpendWise.Models;

namespace SpendWise.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ExpensesDbContext _expensesDbContext;
        private object?[]? id;

        public HomeController(ILogger<HomeController> logger, ExpensesDbContext expensesDbContext)
        {
            _logger = logger;
            _expensesDbContext = expensesDbContext;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Expences()
        {
            var AllExpences = _expensesDbContext.Expences.ToList();
            return View(AllExpences);
        }

        public IActionResult CreateEditExpense()
        {
            if (id != null)
            {
                //editing -> load an item by id
                var expence = _expensesDbContext.Expences.Find(id);
                if (expence != null)
                {

                    return View(expence);
                }
            }
            return View();
        }

        public IActionResult DeleteExpense(int id)
        {
            var expence = _expensesDbContext.Expences.Find(id);
            if (expence != null)
            {
                _expensesDbContext.Expences.Remove(expence);
                _expensesDbContext.SaveChanges();
            }
            return RedirectToAction("Expences");
        }
        public IActionResult CreateEditExpenseForm(Expence model)
        {
            _expensesDbContext.Expences.Add(model);

            _expensesDbContext.SaveChanges();

            return RedirectToAction("Index");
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
