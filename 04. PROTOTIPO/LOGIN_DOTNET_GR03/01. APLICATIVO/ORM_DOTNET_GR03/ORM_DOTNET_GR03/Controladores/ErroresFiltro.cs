using System;
using System.Web.Mvc;
using MongoDB.Driver;
using ORM_DOTNET_GR03.Seguridad;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// Convierte los errores en respuestas JSON con el campo "mensaje".
    /// Se registra como filtro global en FilterConfig.
    /// </summary>
    public class ErroresFiltro : IExceptionFilter
    {
        public void OnException(ExceptionContext filterContext)
        {
            if (filterContext.ExceptionHandled)
            {
                return;
            }
            Exception ex = filterContext.Exception;
            bool esApi = SesionFiltro.Ruta(filterContext).StartsWith("/api/", StringComparison.OrdinalIgnoreCase);
            ActionResult resultado = null;

            var estado = ex as ExcepcionEstado;
            if (estado != null)
            {
                resultado = estado.Campos == null
                    ? RespuestaJson.Mensaje(estado.Estado, estado.Message)
                    : new RespuestaJson(estado.Estado, new { mensaje = estado.Message, campos = estado.Campos });
            }
            else if (ex is HttpAntiForgeryException && !esApi)
            {
                resultado = new RedirectResult("~/login?expirada");
            }
            else if (esApi && ex is MongoWriteException)
            {
                resultado = RespuestaJson.Mensaje(409, "La operacion viola una restriccion en MongoDB: valor duplicado o conflicto de indice.");
            }
            else if (esApi && ex is ArgumentException)
            {
                resultado = RespuestaJson.Mensaje(400, "El JSON contiene tipos o fechas invalidos.");
            }
            else if (esApi)
            {
                Registro.Advertencia("ErroresFiltro", ex.GetBaseException().Message);
                resultado = RespuestaJson.Mensaje(500, "No se pudo completar la operacion.");
            }

            if (resultado != null)
            {
                filterContext.Result = resultado;
                filterContext.ExceptionHandled = true;
            }
        }
    }
}
