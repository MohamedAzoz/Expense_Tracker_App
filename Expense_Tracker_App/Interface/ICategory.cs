using Expense_Tracker_App.Models;

namespace Expense_Tracker_App.Interface
{
    public interface ICategory
    {
        public void Add(Category category);
        public void Update(Category category);
        public void Delete(int id);
        public List<Category> GetAll();
        public Category GetById(int id);
        public Category GetByName(string name);
        public void Save();
    }
}
