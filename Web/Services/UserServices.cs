using Web.Entities;
using Web.Data;

namespace Web.Services
{
    public class UserServices
    {

        void Add(User user)
        {
            MyDbContext db = new MyDbContext();
            db.Users.Add(user);
            db.SaveChanges();


        }

    }
}
