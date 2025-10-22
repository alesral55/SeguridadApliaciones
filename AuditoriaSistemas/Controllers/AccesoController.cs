using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using AuditoriaSistemas.Models;
using AuditoriaSistemas.Models.CustomModels;

namespace AuditoriaSistemas.Controllers
{
    public class AccesoController : Controller
    {
        private readonly string secretKey = "6Ld0UU4qAAAAAFdpY0ZCpu75RnSDIoI1PKDh0d2e";
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();
            return RedirectToAction("login", "Acceso");
        }
        public ActionResult CambiarContrasenia()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public JsonResult cambiarContrasenia(accesos acceso)
        {
            acceso.cui = Session["codigo"].ToString();
            acceso.idRol = Convert.ToInt32(Session["usuario"]);

            int respuesta = acceso.cambiarCntrasenia(acceso);
            if (respuesta == 1)
            {
                Session["cambio"] = 0;
            }
            return Json(respuesta, JsonRequestBehavior.AllowGet);

        }

        [HttpPost]
        public ActionResult Login(accesos oUsuario)
        {

            if (IsRecaptchValid())
            {


                if (oUsuario.contraseña != null)
                {
                    if (oUsuario.tipoUsuario == "on") oUsuario.tipoUsuario = "1";
                    //parse parse = new parse();
                    // oUsuario.contraseña = parse.parsel(oUsuario.contraseña);
                     //oUsuario.contraseña = EncryptionHelper.EncryptString("123");
                    oUsuario.contraseña = EncryptionHelper.EncryptString(oUsuario.contraseña);
                    using (SqlConnection cn = new SqlConnection(ConfigurationManager.ConnectionStrings["Model11"].ToString()))
                    {
                        SqlCommand cmd = new SqlCommand("sp_validarUsuario", cn);
                        cmd.Parameters.AddWithValue("correo", oUsuario.correoInstitucional);
                        cmd.Parameters.AddWithValue("contraseña", oUsuario.contraseña);
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add("Nombre", SqlDbType.VarChar, 200).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("idRol", SqlDbType.Int).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("accesos", SqlDbType.VarChar, 40).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("cui", SqlDbType.VarChar, 40).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("cambio", SqlDbType.Int).Direction = ParameterDirection.Output;
                        cmd.Parameters.Add("idUsuario", SqlDbType.Int).Direction = ParameterDirection.Output;


                        cn.Open();
                        cmd.ExecuteNonQuery();
                        Session["nombre"] = cmd.Parameters["Nombre"].Value.ToString();
                        Session["usuario"] = cmd.Parameters["idRol"].Value.ToString();
                        Session["accesos"] = cmd.Parameters["accesos"].Value.ToString();
                        Session["codigo"] = cmd.Parameters["cui"].Value.ToString();
                        Session["idUsuario"] = cmd.Parameters["idUsuario"].Value.ToString();
                        // SessionHelper.SetUserId(cmd.Parameters["idUsuario"].Value.ToString());
                        cn.Close();
                        oUsuario.idRol = Convert.ToInt32(Session["usuario"]);


                    }

                    if (oUsuario.idRol != 0)
                    {

                        return RedirectToAction("Index", "Home");
                    }
                    else
                    {
                        ViewData["Mensaje"] = "usuario o contraseña incorrecta ";
                        return View();

                    }
                }
                else
                {
                    ViewData["Mensaje"] = "Ingrese su contraseña ";
                    return View();
                }
            }

            else
            {

                ViewData["Mensaje"] = "Por favor confirma con el recaptcha";
                return View();

            }



        }


        public bool IsRecaptchValid()
        {
            var result = false;

            var captchaResponse = Request.Form["g-recaptcha-response"];
            var apiUrl = "https://www.google.com/recaptcha/api/siteverify?secret={0}&response={1}";
            var requestUrl = string.Format(apiUrl, secretKey, captchaResponse);
            var request = (HttpWebRequest)WebRequest.Create(requestUrl);

            using (WebResponse response = request.GetResponse())
            {

                using (StreamReader stream = new StreamReader(response.GetResponseStream()))
                {
                    JObject jResponse = JObject.Parse(stream.ReadToEnd());
                    var isSuccess = jResponse.Value<bool>("success");
                    result = (isSuccess) ? true : false;
                }
            }
            return result;
        }
    }
}