using Bug_Fix_Assignment.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Dal
{
    public class LoginDAL
    {
        public UserModel Login(string username, string password)
        {
            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_LoginUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Username", username);
                cmd.Parameters.AddWithValue("@Password", password);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new UserModel
                    {
                        UserId = Convert.ToInt32(dr["UserId"]),
                        Username = dr["Username"].ToString()
                    };
                }
            }
            return null;
        }
    }
}