using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Web;

namespace AuditoriaSistemas.Models.CustomModels
{
    public class DatosCrea
    {

        public string ObtenerDatosCrea()

        {
            string idUsuario = SessionHelper.GetUserId();
            string datosCrea, pivot, pivot2;
            datosCrea = idUsuario;
            pivot = GetIpAddress();
            pivot2 = pivot.Replace(".", ",");
            datosCrea = datosCrea + ";" + pivot2;
            pivot = GetMacAddress();
            datosCrea = datosCrea + ";" + pivot;
            return datosCrea;

        }

        public static string GetIpAddress()
        {
            string ipAddress = string.Empty;
            NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface ni in interfaces)
            {
                if (ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 || ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet)
                {
                    foreach (UnicastIPAddressInformation ip in ni.GetIPProperties().UnicastAddresses)
                    {
                        if (ip.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        {
                            ipAddress = ip.Address.ToString();
                            break;
                        }
                    }
                    if (!string.IsNullOrEmpty(ipAddress))
                        break;
                }
            }
            return ipAddress;
        }

        public static string GetMacAddress()
        {
            string macAddress = string.Empty;

            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus == OperationalStatus.Up)
                {
                    macAddress = ni.GetPhysicalAddress().ToString();
                    break;
                }
            }
            return macAddress;
        }
    }
}