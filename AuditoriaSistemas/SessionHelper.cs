using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AuditoriaSistemas
{
    public static class SessionHelper
    {
        public static string GetUserId()
        {
            // Verificar que la sesión exista para evitar null exceptions
            return HttpContext.Current.Session["idUsuario"] != null ?
                   HttpContext.Current.Session["idUsuario"].ToString() : null;
        }

        public static void SetUserId(string userId)
        {
            HttpContext.Current.Session["idUsuario"] = userId;
        }
    }
}