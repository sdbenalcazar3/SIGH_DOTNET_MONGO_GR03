using System.Text;
using System.Web.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace ORM_DOTNET_GR03.Utils
{
    /// <summary>
    /// Resultado JSON con codigo de estado. Usa Json.NET con nombres en camelCase para que la vista
    /// reciba los mismos campos que en el proyecto Java (codigoDepartamento, nombre, activo...).
    /// </summary>
    public class RespuestaJson : ActionResult
    {
        private static readonly JsonSerializerSettings CONFIGURACION = new JsonSerializerSettings
        {
            ContractResolver = new CamelCasePropertyNamesContractResolver(),
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            DateFormatString = "yyyy-MM-dd'T'HH:mm:ss"
        };

        public RespuestaJson(int estado, object datos)
        {
            Estado = estado;
            Datos = datos;
        }

        public int Estado { get; private set; }

        public object Datos { get; private set; }

        public static RespuestaJson Ok(object datos)
        {
            return new RespuestaJson(200, datos);
        }

        public static RespuestaJson Mensaje(int estado, string mensaje)
        {
            return new RespuestaJson(estado, new { mensaje = mensaje });
        }

        public static RespuestaJson SinContenido()
        {
            return new RespuestaJson(204, null);
        }

        public override void ExecuteResult(ControllerContext context)
        {
            var response = context.HttpContext.Response;
            response.StatusCode = Estado;
            response.TrySkipIisCustomErrors = true;
            if (Datos == null)
            {
                return;
            }
            response.ContentType = "application/json";
            response.ContentEncoding = Encoding.UTF8;
            response.Write(JsonConvert.SerializeObject(Datos, CONFIGURACION));
        }
    }
}
