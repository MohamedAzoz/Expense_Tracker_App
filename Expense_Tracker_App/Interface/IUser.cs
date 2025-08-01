using Expense_Tracker_App.Models;
namespace Expense_Tracker_App.Interface
{
    public interface IUser
    {
        public void Add(AppUser user);
        public void Update(AppUser user);
        public void Delete(string id);
        public List<AppUser> GetAll();
        public AppUser GetById(string id);
        public AppUser GetByName(string name);
        public void Save();
    }
}
