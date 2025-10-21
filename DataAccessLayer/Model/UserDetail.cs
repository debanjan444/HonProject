using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Model
{
    public class UserDetail
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string EmailId {  get; set; }
        public string Max_Budget {  get; set; }  
        public string Phone {  get; set; }  
        public string Location {  get; set; }   
        public string Property_Type {  get; set; }  


    }
}
