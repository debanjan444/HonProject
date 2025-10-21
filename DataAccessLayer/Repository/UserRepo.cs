using DataAccessLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public class UserRepo:IUserRepository
    {
        private readonly UserDetailDbContext context;
        public UserRepo()
        {
            context = new UserDetailDbContext();    
        }
        public List<UserDetail> GetUserList()
        {
            return context.Users.ToList();



        }
        public UserDetail GetUser(int id) {
            UserDetail u = context.Users.Find(id);
            if(u != null)
            {
                return u;
            }
            else
            {
                return null;
            }
        
        }
        public bool AddUserDetail(UserDetail userDetail)
        {
            context.Users.Add(userDetail);
            int x = context.SaveChanges();
            if(x > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool EditUserDetail(int id, UserDetail newUser)
        {
            UserDetail olduser = context.Users.Find(id);
            if(olduser != null)
            {
                olduser.Id = newUser.Id;
                olduser.FirstName = newUser.FirstName;
                olduser.LastName = newUser.LastName;
                olduser.EmailId = newUser.EmailId;
                olduser.Max_Budget = newUser.Max_Budget;
                olduser.Phone = newUser.Phone;
                olduser.Location = newUser.Location;
                olduser.Property_Type = newUser.Property_Type;
                int x = context.SaveChanges();  
                if(x > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            return false;
        }
        public AdminUser ValidateAdminUser(string email, string password)
        {
            AdminUser ad = context.AdminUsers.Where(u => u.EmailId == email && u.Password == password).FirstOrDefault();
            if (ad != null)
            {
                return ad;
            }
            else
            {
                return null;
            }
        }
    }
}
