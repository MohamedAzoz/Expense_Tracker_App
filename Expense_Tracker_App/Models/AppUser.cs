using Microsoft.AspNetCore.Identity;

namespace Expense_Tracker_App.Models
{
    public class AppUser :IdentityUser
    {
        public List<Transaction> Transactions { get; set; }
        public List<Category> Categories { get; set; }

    }
}
