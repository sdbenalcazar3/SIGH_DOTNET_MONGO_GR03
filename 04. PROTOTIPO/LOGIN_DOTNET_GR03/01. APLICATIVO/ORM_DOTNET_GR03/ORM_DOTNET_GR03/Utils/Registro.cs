using System;
using System.Diagnostics;

namespace ORM_DOTNET_GR03.Utils
{
    /// <summary>
    /// Mensajes de la aplicacion. Se muestran en la ventana Salida (Output) de Visual Studio
    /// al ejecutar con F5, igual que la consola de NetBeans en el proyecto Java.
    /// </summary>
    public static class Registro
    {
        public static void Info(string origen, string mensaje)
        {
            Escribir("INFO", origen, mensaje);
        }

        public static void Advertencia(string origen, string mensaje)
        {
            Escribir("WARN", origen, mensaje);
        }

        private static void Escribir(string nivel, string origen, string mensaje)
        {
            Trace.WriteLine(string.Format("{0:yyyy-MM-dd HH:mm:ss} {1} {2} : {3}", DateTime.Now, nivel, origen, mensaje));
        }
    }
}
