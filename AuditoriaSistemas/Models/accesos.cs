using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using AuditoriaSistemas.Models.CustomModels;

namespace AuditoriaSistemas.Models
{
    public class accesos
    {
        public accesos()
        {
            DatosCrea datos = new DatosCrea();
            datosCrea = datos.ObtenerDatosCrea();
        }

        public string correoInstitucional { get; set; }
        public string contraseña { get; set; }
        public string tipoUsuario { get; set; }
        public int idRol { get; set; }
        public string cui { get; set; }
        public string nuevaContrasenia { get; set; }
        public string datosCrea { get; set; }
        string cadena = ConfigurationManager.ConnectionStrings["Model11"].ConnectionString;

        public int cambiarCntrasenia(accesos alumno)
        {

            alumno.contraseña = EncryptionHelper.EncryptString(alumno.contraseña);
            //alumno.contraseña = EncryptionHelper.EncryptString(alumno.contraseña);
            alumno.nuevaContrasenia = EncryptionHelper.EncryptString(alumno.nuevaContrasenia);
           // alumno.nuevaContrasenia = EncryptionHelper.EncryptString(alumno.nuevaContrasenia);

            //  alumno.contraseña = parse.parsel(alumno.contraseña);
            //  alumno.nuevaContrasenia = parse.parsel(alumno.nuevaContrasenia);
            try
            {

                using (SqlConnection cn = new SqlConnection(cadena))
                {

                    SqlCommand cmd = new SqlCommand("sp_actualizarContrasenia", cn);


                    cmd.Parameters.AddWithValue("@cui", alumno.cui);
                    cmd.Parameters.AddWithValue("@contraseniaActual", alumno.contraseña);
                    cmd.Parameters.AddWithValue("@nuevaContrasenia", alumno.nuevaContrasenia);
                    cmd.Parameters.AddWithValue("@datosCrea", alumno.datosCrea);

                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("resultado", SqlDbType.Int, 32).Direction = ParameterDirection.Output;
                    cn.Open();
                    cmd.ExecuteNonQuery();

                    int resultado = (int)cmd.Parameters["resultado"].Value;

                    return resultado;

                }
            }
            catch (Exception)
            {

                return 0;
            }
        }

        public int restaurarCntrasenia(accesos alumno)
        {
            alumno.nuevaContrasenia = EncryptionHelper.EncryptString(alumno.cui);
            //alumno.nuevaContrasenia = EncryptionHelper.EncryptString(alumno.nuevaContrasenia);
            //parse parse = new parse();
            //alumno.nuevaContrasenia = parse.parsel(alumno.cui);
            try
            {

                using (SqlConnection cn = new SqlConnection(cadena))
                {

                    SqlCommand cmd = new SqlCommand("sp_reinicioContrasenia", cn);


                    cmd.Parameters.AddWithValue("@cui", alumno.cui);
                    cmd.Parameters.AddWithValue("@idRol", alumno.idRol);
                    cmd.Parameters.AddWithValue("@nuevaContrasenia", alumno.nuevaContrasenia);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cn.Open();
                    cmd.ExecuteNonQuery();

                    return 1;

                }
            }
            catch (Exception)
            {

                return 0;
            }
        }

    }
}