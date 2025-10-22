namespace AuditoriaSistemas.Models.CustomModels
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Configuration;
    using System.Data;
    using System.Data.Entity.Spatial;
    using System.Data.SqlClient;
    using AuditoriaSistemas.Models.CustomModels;

    public partial class roles
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public roles()
        {
            Usuarios = new HashSet<Usuarios>();
            DatosCrea datos = new DatosCrea();
            DatosCrea = datos.ObtenerDatosCrea();
        }

        [Key]
        public int idRol { get; set; }

        [StringLength(500)]
        public string descripcionDeRol { get; set; }

        [StringLength(50)]
        public string accesos { get; set; }

        [StringLength(1)]
        public string estado { get; set; }

        [StringLength(700)]
        public string DatosCrea { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Usuarios> Usuarios { get; set; }


        string cadena = ConfigurationManager.ConnectionStrings["Model11"].ConnectionString;

        public List<roles> ObtenerListadoRoles()
        {
            List<roles> ltsRoles = new List<roles>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("[sp_consultarTodosRoles]", cn); // Asegúrate de que este SP existe
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            roles rol = new roles();
                            rol.idRol = dr.GetInt32(0);
                            rol.descripcionDeRol = dr.GetString(1);
                            rol.accesos = dr.GetString(2);
                            rol.estado = dr.GetString(3);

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

        public int InsertarRol(roles nuevoRol)
        {
            int resultado = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertarRol", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@descripcionDeRol", nuevoRol.descripcionDeRol);
                   // cmd.Parameters.AddWithValue("@accesos", nuevoRol.accesos);
                   // cmd.Parameters.AddWithValue("@estado", nuevoRol.estado);
                    cmd.Parameters.AddWithValue("@DatosCrea", nuevoRol.DatosCrea);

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
                throw new Exception("Error al insertar el rol", e);
            }
            return resultado;
        }

        public int ActualizarRol(roles nuevoRol)
        {
            int resultado = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_actualizarRol", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idRol", nuevoRol.idRol);
                    cmd.Parameters.AddWithValue("@descripcionDeRol", nuevoRol.descripcionDeRol);
                    // cmd.Parameters.AddWithValue("@accesos", nuevoRol.accesos);
                    // cmd.Parameters.AddWithValue("@estado", nuevoRol.estado);
                    cmd.Parameters.AddWithValue("@DatosCrea", nuevoRol.DatosCrea);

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
                throw new Exception("Error al insertar el rol", e);
            }
            return resultado;
        }


        public int EliminarRol(roles roles)
        {
            int resultado = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_eliminarRol", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@idRol", roles.idRol);
                    cmd.Parameters.AddWithValue("@DatosCrea", roles.DatosCrea);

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
