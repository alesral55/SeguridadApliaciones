using AuditoriaSistemas.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AuditoriaSistemas.Models.CustomModels;
using AuditoriaSistemas.Permisos;

namespace AuditoriaSistemas.Controllers
{
    [Validar]
    public class BitacorasController : Controller
    {
        // GET: Bitacoras
        public ActionResult Operacion()
        {
            return View();
        }

        [HttpGet]
        public JsonResult ListarOperacionesSistem()
        {
            List<OperacionSistema> Lista = new List<OperacionSistema>();
            OperacionSistema employee = new OperacionSistema();
            Lista = employee.ListadoSistemaOperaciones();
            return Json(Lista, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Maestra()
        {
            return View();
        }

        [HttpGet]
        public JsonResult ListartablaMaestra()
        {
            List<Maestra> Lista = new List<Maestra>();
            Maestra employee = new Maestra();
            Lista = employee.ListadoMaestras();
            return Json(Lista, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Detalle()
        {
            return View();
        }

        [HttpGet]
        public JsonResult ListartarDetalle()
        {
            List<Detalle> Lista = new List<Detalle>();
            Detalle employee = new Detalle();
            Lista = employee.ListadoDetalles();
            return Json(Lista, JsonRequestBehavior.AllowGet);
        }

        public ActionResult ErrorLog()
        {
            return View();
        }

        [HttpGet]
        public JsonResult ListaErrores()
        {
            List<Errorlog> Lista = new List<Errorlog>();
            Errorlog employee = new Errorlog();
            Lista = employee.ListarError();
            return Json(Lista, JsonRequestBehavior.AllowGet);
        }


        public ActionResult Encriptador()
        {
            return View();
        }


        public JsonResult Encriptar(string Cadena)
        {
           string CadenaEncriptada= EncryptionHelper.EncryptString(Cadena);
            return Json(CadenaEncriptada, JsonRequestBehavior.AllowGet);
        }


        public JsonResult Desencriptar(string Cadena)
        {
            string CadenaDesEncriptada = EncryptionHelper.DecryptString(Cadena);
            return Json(CadenaDesEncriptada, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Vitacorizar()
        {
            return View();
        }

        public JsonResult ObtenerVitacoras()
        {
            List<AuditoriaConfig> lts = new List<AuditoriaConfig>();
            AuditoriaConfig audit = new AuditoriaConfig();
            lts = audit.obtenerListado();
            return Json(lts, JsonRequestBehavior.AllowGet);
        }



        public JsonResult EliminarVitacoras(int id)
        {
            AuditoriaConfig au = new AuditoriaConfig();
            int result = au.Eliminar(id);
            return Json(result, JsonRequestBehavior.AllowGet);
        }
    }
}