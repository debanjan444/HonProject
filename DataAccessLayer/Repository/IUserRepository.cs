using DataAccessLayer.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Repository
{
    public interface IUserRepository
    {
        public List<UserDetail> GetUserList();
        public UserDetail GetUser(int id);
        public bool AddUserDetail(UserDetail userDetail);
        public bool EditUserDetail(int id, UserDetail userDetail);
        public AdminUser ValidateAdminUser(string email, string password);
    }
}
