namespace AuditoriaSistemas.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Configuration;
    using System.Data;
    using System.Data.Entity.Spatial;
    using System.Data.SqlClient;

    [Table("AuditoriaConfig")]
    public partial class AuditoriaConfig
    {

        [Key]
        public int IdTabla { get; set; }

        [Required]
        [StringLength(128)]
        public string NombreTabla { get; set; }

        public bool EsAuditable { get; set; }



        string cadena = ConfigurationManager.ConnectionStrings["Model2"].ConnectionString;

        public List<AuditoriaConfig> obtenerListado()
        {
            List<AuditoriaConfig> ltsRoles = new List<AuditoriaConfig>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("[sp_obtenerAuditoria]", cn); // Asegúrate de que este SP existe
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            AuditoriaConfig rol = new AuditoriaConfig();
                            rol.IdTabla = dr.GetInt32(0);
                            rol.NombreTabla = dr.GetString(1);
                            rol.EsAuditable = dr.GetBoolean(2);

                            ltsRoles.Add(rol);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                // Manejo de errores adecuado
                throw;
            }
            return ltsRoles;
        }


        public int Eliminar(int id)
        {
            AuditoriaConfig au = new AuditoriaConfig();
            int resultado = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_eliminar", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@id", id);
                    SqlParameter outputParam = new SqlParameter("@resultado", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    cmd.Parameters.Add(outputParam);

                    cn.Open();
                    cmd.ExecuteNonQuery();
                    resultado = (int)outputParam.Value;
                }
            }
            catch (Exception e)
            {
                throw new Exception("Error al eliminar o alternar el estado del rol", e);
            }
            return resultado;
        }


    }
}
