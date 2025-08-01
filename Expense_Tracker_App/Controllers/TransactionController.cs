using Expense_Tracker_App.Interface;
using Expense_Tracker_App.Models;
using Expense_Tracker_App.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Expense_Tracker_App.Controllers
{
    public class TransactionController : Controller
    {
        public ITransaction transaction;
        private readonly IUser userRepository;
        private readonly ICategory category;

        public TransactionController(ITransaction transaction, IUser userRepository,ICategory category)
        {
            this.transaction = transaction;
            this.userRepository = userRepository;
            this.category = category;
        }
        public IActionResult Transactions()
        {
            var transactions = transaction.GetAll();
            return View("Transactions", transactions);
        }

        [HttpGet]
        public IActionResult Create()
        {
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type= keyValues;
            ViewBag.Category= category.GetAll();
            return View("Create");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Save(AddTransactionViewModel tran)
        {
            if (ModelState.IsValid)
            {
                Transaction item=new Transaction();
                item.Title= tran.Title;
                item.Amount= tran.Amount;
                item.Date= tran.Date;
                item.Type=tran.Type;
                item.CategoryId= tran.CategoryId;
                var name = User.Identity.Name;
                if (name != null)
                {
                    item.UserId = userRepository.GetByName(name).Id;
                    transaction.Add(item);
                    transaction.Save();
                    return RedirectToAction("Transactions");
                }
            }
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type = keyValues;
            ViewBag.Category= category.GetAll();
            return View("Create",tran);
        }

        public IActionResult Delete(int id)
        {
            transaction.Delete(id);
            transaction.Save();
            return RedirectToAction("Transactions");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var tran = transaction.GetById(id);
            
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type = keyValues;
            //ViewBag.Category= category.GetAll();
            return View("Edit", tran);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(EditTransactionViewModel tran)
        {
            if (ModelState.IsValid)
            {
                Transaction transact=transaction.GetById(tran.Id);
                if (transact != null)
                {
                    transact.Title=tran.Title;
                    transact.Amount=tran.Amount;
                    transact.Date=tran.Date;
                    transact.Type=tran.Type;
                    //transact.CategoryId=tran.CategoryId;
                    transaction.Update(transact);
                    transaction.Save();
                    return RedirectToAction("Transactions");
                }
            }
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            //ViewBag.Category= category.GetAll();
            return View("Edit",tran);
        }




    }
}
