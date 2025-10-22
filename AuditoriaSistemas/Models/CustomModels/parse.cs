using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace AuditoriaSistemas.Models.CustomModels
{
    public class parse
    {
        public string parsel(string parse)
        {
            StringBuilder Sb = new StringBuilder();
            using (SHA256 hash = SHA256Managed.Create())
            {
                Encoding enc = Encoding.UTF8;
                byte[] result = hash.ComputeHash(enc.GetBytes(parse));
                foreach (byte b in result)
                    Sb.Append(b.ToString("x4"));
            }
            return Sb.ToString();
        }
    }
}