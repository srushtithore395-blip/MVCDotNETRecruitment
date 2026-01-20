using Bug_Fix_Assignment.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Bug_Fix_Assignment.Dal
{
    public class InboundDAL
    {
        //---------================================ LIST  ================================
        public List<InboundModel> GetAll()
        {
            List<InboundModel> list = new List<InboundModel>();

            using (SqlConnection con = DBHelper.GetConnection())
            {
                SqlCommand cmd = new SqlCommand("sp_GetInbound", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new InboundModel
                    {
                        InboundId = Convert.ToInt32(dr["InboundId"]),
                        PortCallId = dr["PortCallId"]?.ToString(),
                        VesselName = dr["VesselName"]?.ToString(),
                        PortOfDischarge = dr["PortOfDischarge"]?.ToString(),
                        ETA = dr["ETA"] == DBNull.Value
                                ? DateTime.MinValue
                                : Convert.ToDateTime(dr["ETA"]),
                        RefNo = dr["RefNo"]?.ToString(),
                        RcnNo = dr["RcnNo"]?.ToString(),
                        LoadPort = dr["LoadPort"]?.ToString()
                    });
                }
            }
            return list;
        }

        public InboundModel GetById(int id)
        {
           
                InboundModel model = null;

                using (SqlConnection con = DBHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_GetInboundById", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InboundId", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        model = new InboundModel
                        {
                            InboundId = Convert.ToInt32(dr["InboundId"]),
                            PortCallId = dr["PortCallId"]?.ToString(),
                            VesselName = dr["VesselName"]?.ToString(),
                            PortOfDischarge = dr["PortOfDischarge"]?.ToString(),
                            ETA = dr["ETA"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(dr["ETA"]),
                            RefNo = dr["RefNo"]?.ToString(),
                            RcnNo = dr["RcnNo"]?.ToString(),
                            LoadPort = dr["LoadPort"]?.ToString(),

                            VoyageNo = dr["VoyageNo"]?.ToString(),
                            LastPortOfCall = dr["LastPortOfCall"]?.ToString(),
                            MasterName = dr["MasterName"]?.ToString(),
                            ContactNumber = dr["ContactNumber"]?.ToString(),
                            Email = dr["Email"]?.ToString(),
                            CheckerDetails = dr["CheckerDetails"]?.ToString(),
                            OwnerDetails = dr["OwnerDetails"]?.ToString(),
                            ReceiverDetails = dr["ReceiverDetails"]?.ToString(),
                            SurveyorDetails = dr["SurveyorDetails"]?.ToString(),
                            ShippingDetails = dr["ShippingDetails"]?.ToString(),
                            LighteringOperations = dr["LighteringOperations"]?.ToString(),
                            StevedoreOperations = dr["StevedoreOperations"]?.ToString()
                        };
                    }
                }
                return model;
            }

            // UPDATE (Edit - POST)
            public bool Update(InboundModel model)
            {
                using (SqlConnection con = DBHelper.GetConnection())
                {
                    SqlCommand cmd = new SqlCommand("sp_UpdateInbound", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@InboundId", model.InboundId);
                    cmd.Parameters.AddWithValue("@PortCallId", model.PortCallId);
                    cmd.Parameters.AddWithValue("@VesselName", model.VesselName);
                    cmd.Parameters.AddWithValue("@PortOfDischarge", model.PortOfDischarge);
                    cmd.Parameters.AddWithValue("@ETA", model.ETA);
                    cmd.Parameters.AddWithValue("@RefNo", model.RefNo);
                    cmd.Parameters.AddWithValue("@RcnNo", model.RcnNo);
                    cmd.Parameters.AddWithValue("@LoadPort", model.LoadPort);

                    cmd.Parameters.AddWithValue("@VoyageNo", model.VoyageNo);
                    cmd.Parameters.AddWithValue("@LastPortOfCall", model.LastPortOfCall);
                    cmd.Parameters.AddWithValue("@MasterName", model.MasterName);
                    cmd.Parameters.AddWithValue("@ContactNumber", model.ContactNumber);
                    cmd.Parameters.AddWithValue("@Email", model.Email);
                    cmd.Parameters.AddWithValue("@CheckerDetails", model.CheckerDetails);
                    cmd.Parameters.AddWithValue("@OwnerDetails", model.OwnerDetails);
                    cmd.Parameters.AddWithValue("@ReceiverDetails", model.ReceiverDetails);
                    cmd.Parameters.AddWithValue("@SurveyorDetails", model.SurveyorDetails);
                    cmd.Parameters.AddWithValue("@ShippingDetails", model.ShippingDetails);
                    cmd.Parameters.AddWithValue("@LighteringOperations", model.LighteringOperations);
                    cmd.Parameters.AddWithValue("@StevedoreOperations", model.StevedoreOperations);

                    con.Open();
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        
    }


}


