using Expense_Tracker_App.Data;
using Expense_Tracker_App.Interface;
using Expense_Tracker_App.Models;

namespace Expense_Tracker_App.Repository
{
    public class UserRepository : IUser
    {
        private AppDbContext context;

        public UserRepository(AppDbContext context)
        {
            this.context = context;
        }
        public void Add(AppUser user)
        {
            context.Users.Add(user);
        }

        public void Update(AppUser user)
        {
            context.Users.Update(user);
        }

        public void Delete(string id)
        {
           var user= GetById(id);
           context.Users.Remove(user);
        }

        public List<AppUser> GetAll()
        {
            return context.Users.ToList();
        }

        public AppUser GetById(string id)
        {
            var user=context.Users.FirstOrDefault(x=>x.Id==id);
            if (user != null)
            {
                return user;
            }
            throw new Exception("Not Found this User");
        }

        public AppUser GetByName(string name)
        {
            var user = context.Users.FirstOrDefault(x => x.UserName == name);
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
