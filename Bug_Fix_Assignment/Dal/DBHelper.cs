using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Dal
{
    public class DBHelper
    {
        public static SqlConnection GetConnection()
        {
            string conStr = ConfigurationManager
                                .ConnectionStrings["DBCS"]
                                .ConnectionString;

            return new SqlConnection(conStr);
        }
    }
}