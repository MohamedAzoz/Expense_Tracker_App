using Expense_Tracker_App.Data;
using Expense_Tracker_App.Interface;
using Expense_Tracker_App.Models;
using Microsoft.EntityFrameworkCore;

namespace Expense_Tracker_App.Repository
{
    public class CategoryRepository : ICategory
    {
        private readonly AppDbContext context;

        public CategoryRepository(AppDbContext context)
        {
            this.context = context;
        }

        public void Add(Category user)
        {
            context.Categories.Add(user);
        }

        public void Update(Category user)
        {
            context.Categories.Update(user);
        }

        public void Delete(int id)
        {
            var user = GetById(id);
            context.Categories.Remove(user);
        }

        public List<Category> GetAll()
        {
            return context.Categories.ToList();
        }

        public Category GetById(int id)
        {
            var user = context.Categories.Include(x=>x.TransactionList).FirstOrDefault(x => x.Id == id);
            if (user != null)
            {
                return user;
            }
            throw new Exception("Not Found this User");
        }

        public Category GetByName(string name)
        {
            var user = context.Categories.FirstOrDefault(x => x.Name == name);
            if (user != null)
            {
                return user;
            }
            throw new Exception("Not Found this User");
        }

        public void Save()
        {
            context.SaveChanges();
        }


    }
}
