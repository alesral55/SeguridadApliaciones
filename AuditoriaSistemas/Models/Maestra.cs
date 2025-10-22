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
    public class Maestra
    {

        public int IdTrans { get; set; }


        public string NameTabla { get; set; }


        public int IdOperacion { get; set; }

        public string TipoOperacion { get; set; }


        public string LlaveFila { get; set; }


        public int IdUsuario { get; set; }

        public string NombreUsuario { get; set; }

        public DateTime FechaOp { get; set; }


        public string UsuarioBDD { get; set; }

        public string IpCrea { get; set; }


        public string MacAdress { get; set; }



        string cadena = ConfigurationManager.ConnectionStrings["Model1"].ConnectionString;

        public List<Maestra> ListadoMaestras()
        {
            List<Maestra> lts = new List<Maestra>();
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("Sp_ListarMaestra", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        int IdTrans = dr["IdTrans"] != DBNull.Value ? Convert.ToInt32(dr["IdTrans"]) : 0;
                        string NameTabla = dr["NameTabla"].ToString();
                        string TipoOperacion = dr["TipoOperacion"].ToString();
                        string LlaveFila = dr["LlaveFila"].ToString();
                        string NombreUsuario = dr["NombreUsuario"].ToString();
                        DateTime FechaOp = Convert.ToDateTime(dr["FechaOp"]);
                        string UsuarioBDD = dr["UsuarioBDD"].ToString();
                        string IpCrea = dr["IpCrea"].ToString();
                        string MacAdress = dr["MacAdress"].ToString();


                        lts.Add(new Maestra
                        {
                            IdTrans = IdTrans,
                            NameTabla = NameTabla,
                            TipoOperacion = TipoOperacion,
                            LlaveFila = LlaveFila,
                            NombreUsuario = NombreUsuario,
                            FechaOp = FechaOp,
                            UsuarioBDD = UsuarioBDD,
                            IpCrea = IpCrea,
                            MacAdress = MacAdress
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