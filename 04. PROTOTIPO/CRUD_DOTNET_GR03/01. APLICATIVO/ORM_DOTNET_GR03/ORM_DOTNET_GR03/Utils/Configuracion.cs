using System;
using System.Configuration;

namespace ORM_DOTNET_GR03.Utils
{
    /// <summary>
    /// Lee la configuracion: primero la variable de entorno (si existe) y luego appSettings de Web.config.
    /// Asi las credenciales del correo no tienen que escribirse en el codigo.
    /// </summary>
    public static class Configuracion
    {
        public static string Texto(string clave, string variableEntorno, string defecto)
        {
            string valor = string.IsNullOrEmpty(variableEntorno) ? null : Environment.GetEnvironmentVariable(variableEntorno);
            if (string.IsNullOrEmpty(valor))
            {
                valor = ConfigurationManager.AppSettings[clave];
            }
            return string.IsNullOrEmpty(valor) ? defecto : valor;
        }

        public static bool Booleano(string clave, string variableEntorno, bool defecto)
        {
            bool resultado;
            return bool.TryParse(Texto(clave, variableEntorno, null), out resultado) ? resultado : defecto;
        }

        public static int Entero(string clave, string variableEntorno, int defecto)
        {
            int resultado;
            return int.TryParse(Texto(clave, variableEntorno, null), out resultado) ? resultado : defecto;
        }
    }
}
