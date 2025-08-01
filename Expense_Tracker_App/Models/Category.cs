namespace Expense_Tracker_App.Models
{
    public class Category
    {
        // Type(Income/Expense)
        public int Id { get; set; }
        public string Name { get; set; }
        public Type Type { get; set; }



        public string UserId { get; set; }
        public AppUser User { get; set; }

        public List<Transaction> TransactionList { get; set; }

    }
}
