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

    public partial class Usuarios
    {
        public Usuarios(){
            DatosCrea datos = new DatosCrea();
            DatosCrea = datos.ObtenerDatosCrea();
        }


        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idUsuarios { get; set; }

        [Key]
        [StringLength(30)]
        public string CUI { get; set; }

        [Required]
        [StringLength(100)]
        public string primerNombre { get; set; }

        [StringLength(300)]
        public string segundoNombre { get; set; }

        [Required]
        [StringLength(100)]
        public string primerApellido { get; set; }

        [StringLength(300)]
        public string segundoApellido { get; set; }

        [Column(TypeName = "date")]
        public DateTime fechaDeNacimiento { get; set; }

        [Required]
        [StringLength(255)]
        public string correo { get; set; }

        [StringLength(15)]
        public string telefono { get; set; }

        [Required]
        [StringLength(1)]
        public string genero { get; set; }

        public int? idRol { get; set; }

        public string contrasenia { get; set; }

        public bool? requiereCambio { get; set; }

        [StringLength(1)]
        public string estado { get; set; }

        [StringLength(300)]
        public string direccion { get; set; }

        public string fotografia { get; set; }

        [Column(TypeName = "date")]
        public DateTime? fechaCambioPasword { get; set; }

        public DateTime? FechaCreacion { get; set; }

        [StringLength(700)]
        public string DatosCrea { get; set; }

        public virtual roles roles { get; set; }

        string cadena = ConfigurationManager.ConnectionStrings["Model11"].ConnectionString;

        public int InsertarUsuario(Usuarios usuario)
        {
            int resultado = 0;
            usuario.contrasenia = EncryptionHelper.EncryptString(usuario.CUI);

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_insertarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CUI", usuario.CUI);
                    cmd.Parameters.AddWithValue("@primerNombre", usuario.primerNombre);
                    cmd.Parameters.AddWithValue("@segundoNombre", usuario.segundoNombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@primerApellido", usuario.primerApellido);
                    cmd.Parameters.AddWithValue("@segundoApellido", usuario.primerApellido ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaDeNacimiento", usuario.fechaDeNacimiento);
                    cmd.Parameters.AddWithValue("@correo", usuario.correo);
                    cmd.Parameters.AddWithValue("@telefono", usuario.telefono);
                    cmd.Parameters.AddWithValue("@genero", usuario.genero);
                    cmd.Parameters.AddWithValue("@idRol", usuario.idRol);
                    cmd.Parameters.AddWithValue("@contrasenia", usuario.contrasenia);
                    cmd.Parameters.AddWithValue("@direccion", usuario.direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fotografia", usuario.fotografia);
                    cmd.Parameters.AddWithValue("@datosCrea", usuario.DatosCrea);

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
                throw new Exception("Error al insertar usuario", e);
            }
            return resultado;
        }



        public Usuarios ConsultarUsuarioPorCUI(string cui)
        {
            Usuarios usuario = new Usuarios();
            using (SqlConnection connection = new SqlConnection(cadena))
            {
                using (SqlCommand command = new SqlCommand("SP_ConsultarUsuarioPorCUI", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CUI", cui);

                    connection.Open();
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {


                            usuario.idUsuarios = Convert.ToInt32(reader["idUsuarios"]);
                            usuario.CUI = reader["CUI"].ToString();
                            usuario.primerNombre = reader["primerNombre"].ToString();
                            usuario.segundoNombre = reader["segundoNombre"].ToString();
                            usuario.primerApellido = reader["primerApellido"].ToString();
                            usuario.segundoApellido = reader["segundoApellido"].ToString();
                            usuario.fechaDeNacimiento = Convert.ToDateTime(reader["fechaDeNacimiento"]);
                            usuario.correo = reader["correo"].ToString();
                            usuario.telefono = reader["telefono"].ToString();
                            usuario.genero = Convert.ToString(reader["genero"]);
                            usuario.idRol = reader["idRol"] as int?;
                            usuario.contrasenia = reader["contrasenia"].ToString();
                            usuario.requiereCambio = reader["requiereCambio"] as bool?;
                            usuario.estado = Convert.ToString(reader["estado"]);
                            usuario.direccion = reader["direccion"].ToString();
                            usuario.fotografia = reader["fotografia"].ToString();
                            usuario.fechaCambioPasword = reader["fechaCambioPasword"] as DateTime?;
                            usuario.FechaCreacion = reader["FechaCreacion"] as DateTime?;

                            
                        }
                    }
                }
            }

            return usuario;
        }

        public int ActualizarUsuario(Usuarios usuario)
        {
            int resultado = 0;

            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_actualizarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CUI", usuario.CUI);
                    cmd.Parameters.AddWithValue("@primerNombre", usuario.primerNombre);
                    cmd.Parameters.AddWithValue("@segundoNombre", usuario.segundoNombre ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@primerApellido", usuario.primerApellido);
                    cmd.Parameters.AddWithValue("@segundoApellido", usuario.segundoApellido ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fechaDeNacimiento", usuario.fechaDeNacimiento);
                    cmd.Parameters.AddWithValue("@correo", usuario.correo);
                    cmd.Parameters.AddWithValue("@telefono", usuario.telefono ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@genero", usuario.genero);
                    cmd.Parameters.AddWithValue("@idRol", usuario.idRol ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@direccion", usuario.direccion ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@fotografia", usuario.fotografia ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@datosCrea", usuario.DatosCrea);

                    // Parámetro de salida para capturar el resultado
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
                throw new Exception("Error al actualizar usuario", e);
            }

            return resultado;
        }

        public List<Usuarios> ObtenerListadoUsuarios()
        {
            List<Usuarios> ltsUsuarios = new List<Usuarios>();
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    SqlCommand cmd = new SqlCommand("sp_obtenerUsuarios", cn); // Asegúrate de que este SP existe
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;

                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            Usuarios usurio = new Usuarios();
                            usurio.CUI = dr.GetString(0);
                            usurio.primerNombre = dr.GetString(1);
                            usurio.primerApellido = dr.GetString(2);
                            usurio.correo = dr.GetString(3);

                            ltsUsuarios.Add(usurio);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                // Manejo de errores adecuado
                throw;
            }
            return ltsUsuarios;
        }


        public int EliminarUsuario(string CUI )
        {
            int resultado = 0;
            try
            {
                using (SqlConnection cn = new SqlConnection(cadena))
                {
                    Usuarios usuarios = new Usuarios();
                    SqlCommand cmd = new SqlCommand("sp_eliminarUsuario", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CUI", CUI);
                    cmd.Parameters.AddWithValue("@DatosCrea", usuarios.DatosCrea);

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
