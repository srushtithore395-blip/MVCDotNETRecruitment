using Bug_Fix_Assignment.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Dal
{
    public class MarksNOSDAL
    {
        public List<MarksNOSModel> GetAll()
        {
            List<MarksNOSModel> list = new List<MarksNOSModel>();

            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetMarksNOS", con);
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new MarksNOSModel
                    {
                        Id = Convert.ToInt32(dr["Id"]),
                        Name = dr["Name"].ToString(),
                        Status = dr["Status"].ToString()
                    });
                }
            }
            return list;
        }


    }
}