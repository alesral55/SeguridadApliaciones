using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace AuditoriaSistemas.Permisos
{
    public class Validar : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            int cambioValue;
            if (HttpContext.Current.Session["usuario"] == null)
            {
                filterContext.Result = new RedirectResult("~/Acceso/Login");
            }
            else if (HttpContext.Current.Session["cambio"] != null && int.TryParse(HttpContext.Current.Session["cambio"].ToString(), out cambioValue))
            {
                if (cambioValue == 1)
                {
                    filterContext.Result = new RedirectResult("~/Acceso/CambiarContrasenia");
                }
                else
                {
                    // No es necesario realizar una redirección en este caso.
                    // Los usuarios pueden acceder a la página actual.
                }
            }
            base.OnActionExecuting(filterContext);
        }
    }
}