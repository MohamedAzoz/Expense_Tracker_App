using Expense_Tracker_App.Data;
using Expense_Tracker_App.Interface;
using Expense_Tracker_App.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Expense_Tracker_App.Repository
{
    public class TransactionRepository : ITransaction
    {
        private readonly AppDbContext context;

        public TransactionRepository(AppDbContext context)
        {
            this.context = context;
        }

        public void Add(Transaction transaction)
        {
            context.Transactions.Add(transaction);
        }

        public void Update(Transaction transaction)
        {
            context.Transactions.Update(transaction);
        }

        public void Delete(int id)
        {
            var transaction = GetById(id);
            context.Transactions.Remove(transaction);
        }

        public List<Transaction> GetAll()
        {
            return context.Transactions.ToList();
        }

        public Transaction GetById(int id)
        {
            var transaction = context.Transactions.FirstOrDefault(x => x.Id == id);
            if (transaction != null)
            {
                return transaction;
            }
            throw new Exception("Not Found this transaction");
        }

        public List<Transaction> GetAllByDate(DateTime date)
        {
            var transactions = context.Transactions.Where(x => x.Date == date).ToList();
            if (transactions != null)
            {
                return transactions;
            }
            throw new Exception("Not Found any transaction");
        }

        public List<Transaction> GetAllByType(string type)
        {
            var transactions = context.Transactions.Where(x => x.Type.ToString() == type).ToList();
            if (transactions != null)
            {
                return transactions;
            }
            throw new Exception("Not Found any transaction");
        }

        public List<Transaction> GetAllByCategoryId(int id)
        {
            var transactions = context.Transactions.Where(x => x.CategoryId == id).ToList();
            if (transactions != null)
            {
                return transactions;
            }
            throw new Exception("Not Found any transaction");
        }
        public Transaction GetByName(string title)
        {
            var transaction = context.Transactions.FirstOrDefault(x => x.Title == title);
            if (transaction != null)
            {
                return transaction;
            }
            throw new Exception("Not Found this transaction");
        }

        public void Save()
        {
            context.SaveChanges();
        }

        
    }
}

