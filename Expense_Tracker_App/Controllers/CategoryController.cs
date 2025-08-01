using Expense_Tracker_App.Interface;
using Expense_Tracker_App.Models;
using Expense_Tracker_App.Repository;
using Expense_Tracker_App.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace Expense_Tracker_App.Controllers
{
    public class CategoryController : Controller
    {
        private ICategory category;
        private IUser userRepository;
        private readonly ITransaction transaction;

        public CategoryController(ICategory category, IUser userRepository, ITransaction transaction)
        {
            this.category = category;
            this.userRepository = userRepository;
            this.transaction = transaction;
        }
       
        
        public IActionResult Index()
        {
            var categories = category.GetAll();
            return View("Index",categories);
        }
        
        public IActionResult Add()
        {
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type = keyValues;
            return View("Add");
        }
        
        public IActionResult SaveAdd(CategoryViewModel model)
        {
            if (ModelState.IsValid)
            {
                Category category1 = new Category();
                category1.Name = model.Name;
                category1.Type = model.Type;
                var name = User.Identity.Name;
             if (name != null)
                { 
                    category1.UserId = userRepository.GetByName(name).Id;
                category.Add(category1);
                category.Save();
                return RedirectToAction("Index");
              }
            }
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type = keyValues;
            return View("Add",model);
        }

        public IActionResult Delete(int id)
        {
            var items =transaction.GetAllByCategoryId(id);
            if (items.Any())
            {
                foreach (var item1 in items)
                {
                    transaction.Delete(item1.Id);
                    transaction.Save();
                }
            }
            category.Delete(id);
            category.Save();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type = keyValues;
            var item=category.GetById(id);
            return View("Edit", item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveEdit(Category model)
        {
            if (ModelState.IsValid)
            {
                Category item =category.GetById(model.Id) ;
                if (item != null)
                {
                    item.Name = model.Name;
                    item.Type = model.Type;
                    category.Update(item);
                    category.Save();
                    return RedirectToAction("Index");
                }
            }
            List<Models.Type> keyValues = new List<Models.Type>();
            keyValues.Add(Models.Type.Expense);
            keyValues.Add(Models.Type.Income);
            ViewBag.Type = keyValues;
            return View("Edit",model);
        }


    }
}
