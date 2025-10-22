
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
    public class Detalle
    {
        public long IdDetalle { get; set; }

        public int? IdTransaccion { get; set; }

        public string NombreColumna { get; set; }


        public string DatoAnterior { get; set; }

        public string DatoNuevo { get; set; }


        string cadena = ConfigurationManager.ConnectionStrings["Model2"].ConnectionString;

        public List<Detalle> ListadoDetalles()
        {
            List<Detalle> lts = new List<Detalle>();
            try
            {
                using (SqlConnection con = new SqlConnection(cadena))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("sp_ListarDetalles", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        int IdDetalle = dr["IdDetalle"] != DBNull.Value ? Convert.ToInt32(dr["IdDetalle"]) : 0;
                        int IdTransaccion = dr["IdTransaccion"] != DBNull.Value ? Convert.ToInt32(dr["IdTransaccion"]) : 0;
                        string NombreColumna = dr["NombreColumna"].ToString();
                        string DatoAnterior = dr["DatoAnterior"].ToString();
                        string DatoNuevo = dr["DatoNuevo"].ToString();

                        lts.Add(new Detalle
                        {
                            IdDetalle = IdDetalle,
                            IdTransaccion = IdTransaccion,
                            NombreColumna = NombreColumna,
                            DatoAnterior = DatoAnterior,
                            DatoNuevo = DatoNuevo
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