using AuditoriaSistemas.Permisos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AuditoriaSistemas.Permisos;
using AuditoriaSistemas.Models.CustomModels;
namespace AuditoriaSistemas.Controllers
{
    [Validar]
    public class HomeController : Controller
    {

        public ActionResult Index()
        {
            return View();
        }
        #region Roles
        public ActionResult Roles()
        {
            return View();
        }

        public JsonResult ObtenerRoles()
        {
            List<roles> ltsRoles = new List<roles>();
            roles rol = new roles();
            ltsRoles = rol.ObtenerListadoRoles();
            return Json(ltsRoles, JsonRequestBehavior.AllowGet);
        }


        [HttpPost]
        public JsonResult EliminarRol(roles rol)
        {
            int result = rol.EliminarRol(rol);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InsertarRol(roles rol)
        {
            int result = rol.InsertarRol(rol);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ActualizarRol(roles rol)
        {
            int result = rol.ActualizarRol(rol);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion Roles

        #region Usuarios
        public ActionResult Usuarios()
        {
            return View();
        }

        public ActionResult ActualizarUsuarios()
        {
            return View();
        }
        public JsonResult ObtenerUsuarioPorCUI(string cui)
        {
            Usuarios usuarios = new Usuarios();
            usuarios = usuarios.ConsultarUsuarioPorCUI(cui);
            return Json(usuarios, JsonRequestBehavior.AllowGet);
        }
        /*
        public JsonResult ObtenerUsuarios()
        {
            List<Usuarios> ltsRoles = new List<Usuarios>();
            Usuarios usuario = new Usuarios();
            ltsRoles = rol.ObtenerListadoRoles();
            return Json(ltsRoles, JsonRequestBehavior.AllowGet);
        }*/

        public JsonResult EliminarUsuarios(string cui)
        {
            Usuarios usuarios = new Usuarios();
            int result = usuarios.EliminarUsuario(cui);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult InsertarUsuarios(Usuarios usuarios)
        {
            int result = usuarios.InsertarUsuario(usuarios);
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult ActualizarUsuario(Usuarios usuario)
        {
            int result = usuario.ActualizarUsuario(usuario);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
        #endregion Usuarios

        public ActionResult ListadoUsuarios()
        {
            return View();
        }

        public JsonResult ObtenerListadoUsuarios() {
            Usuarios usurio = new Usuarios();
            List<Usuarios> lts = new List<Usuarios>();
            lts = usurio.ObtenerListadoUsuarios();
            return Json(lts, JsonRequestBehavior.AllowGet);

        }
    }
}