using Bug_Fix_Assignment.Dal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Bal
{
    public class LoginBAL
    {
        LoginDAL dal = new LoginDAL();

        public Models.UserModel Authenticate(string user, string pass)
        {
            return dal.Login(user, pass);
        }
    }
}