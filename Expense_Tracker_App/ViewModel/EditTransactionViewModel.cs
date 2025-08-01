using System.ComponentModel.DataAnnotations;

namespace Expense_Tracker_App.ViewModel
{
    public class EditTransactionViewModel
    {
        public int Id { get; set; }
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
    }
}
