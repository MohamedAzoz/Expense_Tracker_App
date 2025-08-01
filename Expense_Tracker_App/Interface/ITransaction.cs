using Expense_Tracker_App.Models;
namespace Expense_Tracker_App.Interface
{
    public interface ITransaction
    {
        public void Add(Transaction transaction);
        public void Update(Transaction transaction);
        public void Delete(int id);
        public List<Transaction> GetAll();
        public List<Transaction> GetAllByType(string type);
        public List<Transaction> GetAllByCategoryId(int id);
        public List<Transaction> GetAllByDate(DateTime date);
        public Transaction GetById(int id);
        public Transaction GetByName(string title);
        public void Save();
    }
}
