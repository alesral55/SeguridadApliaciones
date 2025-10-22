using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;

namespace AuditoriaSistemas.Models
{
    public class Errorlog
    {

        public int ErrorLogID { get; set; }

        public string ErrorMessage { get; set; }

        public DateTime ErrorTime { get; set; }

        string cadena = ConfigurationManager.ConnectionStrings["Model1"].ConnectionString;

        public List<Errorlog> ListarError()
        {
            List<Errorlog> lts = new List<Errorlog>();
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Sp_ErrorLog", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        int ErrorLogID = dr["ErrorLogID"] != DBNull.Value ? Convert.ToInt32(dr["ErrorLogID"]) : 0;
                        string ErrorMessage = dr["ErrorMessage"].ToString();
                        DateTime ErrorTime = Convert.ToDateTime(dr["ErrorTime"]);

                        lts.Add(new Errorlog
                        {
                            ErrorLogID = ErrorLogID,
                            ErrorMessage = ErrorMessage,
                            ErrorTime = ErrorTime
                        });
                    }
                }
            }
            catch (Exception)
            {

                throw;
            }
            return lts;
        }

    }
}