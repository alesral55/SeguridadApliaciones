
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.Configuration;
    using System.Data.SqlClient;
    using System.Data;
    using System.Linq;
    using System.Web;

    namespace AuditoriaSistemas.Models
    {
        public class OperacionSistema
        {


            public int IdTrans { get; set; }

            public string TipoOperacion { get; set; }


            public string Descripcion { get; set; }


            public string Usuario { get; set; }

            public string NombreUsuario { get; set; }

            public DateTime FechaInicioOp { get; set; }


            public DateTime FechaFinOp { get; set; }

            public decimal? TiempoOperacion { get; set; }



            string cadena = ConfigurationManager.ConnectionStrings["Model1"].ConnectionString;

            public List<OperacionSistema> ListadoSistemaOperaciones()
            {
                List<OperacionSistema> lts = new List<OperacionSistema>();
                try
                {
                    using (SqlConnection con = new SqlConnection(cadena))
                    {
                        con.Open();
                        SqlCommand cmd = new SqlCommand("sp_ListaOpSistema", con);
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataReader dr = cmd.ExecuteReader();
                        while (dr.Read())
                        {
                            int IdTrans = dr["IdTrans"] != DBNull.Value ? Convert.ToInt32(dr["IdTrans"]) : 0;
                            string TipoOperacion = dr["TipoOperacion"].ToString();
                            string Descripcion = dr["Descripcion"].ToString();
                            string NombreUsuario = dr["NombreUsuario"].ToString();
                            DateTime FechaInicioOp = Convert.ToDateTime(dr["FechaInicioOp"]);
                            DateTime FechaFinOp = Convert.ToDateTime(dr["FechaFinOp"]);
                            int TiempoOperacion = dr["TiempoOperacion"] != DBNull.Value ? Convert.ToInt32(dr["TiempoOperacion"]) : 0;

                            lts.Add(new OperacionSistema
                            {
                                IdTrans = IdTrans,
                                TipoOperacion = TipoOperacion,
                                Descripcion = Descripcion,
                                NombreUsuario = NombreUsuario,
                                FechaInicioOp = FechaInicioOp,
                                FechaFinOp = FechaFinOp,
                                TiempoOperacion = TiempoOperacion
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