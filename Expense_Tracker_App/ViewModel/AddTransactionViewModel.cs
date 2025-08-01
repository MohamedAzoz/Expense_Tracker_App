using Expense_Tracker_App.Models;

using System.ComponentModel.DataAnnotations;

namespace Expense_Tracker_App.ViewModel
{
    public class AddTransactionViewModel
    {
        [Required]
        [MaxLength(25)]
        [MinLength(3)]
        public string Title { get; set; }
        [Required]
        public int Amount { get; set; }
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public Models.Type Type { get; set; }
        public int CategoryId { get; set; }
    }
}
