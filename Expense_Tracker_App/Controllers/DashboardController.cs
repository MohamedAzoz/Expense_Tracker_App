using Expense_Tracker_App.Data;
using Expense_Tracker_App.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker_App.Controllers
{
    public class DashboardController : Controller
    {
        private readonly ITransaction transaction;
        private readonly AppDbContext context;

        public DashboardController(ITransaction transaction, AppDbContext context)
        {
            this.transaction = transaction;
            this.context = context;
        }

        public IActionResult Index()
        {
           
            var data = context.Transactions
               .Include(t => t.Category)
               .Where(t => t.Category.Type == Models.Type.Expense)
               .GroupBy(t => t.Category.Name)
               .Select(g => new {
                   Category = g.Key,
                   Total = g.Sum(t => t.Amount)
               })
               .ToList();

            ViewBag.Categories = data.Select(d => d.Category).ToList();
            ViewBag.Amounts = data.Select(d => d.Total).ToList();
            return View("Index");
        }

        public IActionResult ToutalAmount()
        {
            int amountExpense = 0;
            int amountIncome = 0;
            int amount = 0;
            var transactionsIncome = transaction.GetAllByType(Models.Type.Income.ToString());
            var transactionsExpense = transaction.GetAllByType(Models.Type.Expense.ToString());
            if (transactionsIncome.Any()&& transactionsExpense.Any())
            {
                foreach (var item in transactionsIncome)
                {
                    amountIncome += item.Amount;
                }
                foreach (var item in transactionsExpense)
                {
                    amountExpense += item.Amount;
                }
                amount = amountIncome-amountExpense;
                return Json(amount);
            }
            return Json(amount);
        }

        public IActionResult AmountExpense()
        {
            int amountExpense = 0;
            var transactionsExpense = transaction.GetAllByType(Models.Type.Expense.ToString());
            if (transactionsExpense.Any())
            {
                foreach (var item in transactionsExpense)
                {
                    amountExpense += item.Amount;
                }
                return Json(amountExpense);
            }
            return Json(amountExpense);
        }

        public IActionResult AmountIncome()
        {
            int amountIncome = 0;
            var transactionsIncome = transaction.GetAllByType(Models.Type.Income.ToString());
            if (transactionsIncome.Any())
            {
                foreach (var item in transactionsIncome)
                {
                    amountIncome += item.Amount;
                }
                return Json(amountIncome);
            }
            return Json(amountIncome);
        }

    }
}
