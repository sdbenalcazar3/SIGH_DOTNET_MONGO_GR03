using System;
using System.Web.Mvc;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Seguridad
{
    /// <summary>
    /// Controla el acceso a las rutas privadas (equivale a SesionInterceptor de Spring MVC):
    /// - Sin sesion: /inicio redirige a /login y la API (/api/...) responde 401.
    /// - /api/departamentos requiere la opcion DEP en alguno de los perfiles vigentes (403).
    /// Se registra como filtro global en FilterConfig y se ejecuta antes que el controlador.
    /// </summary>
    public class SesionFiltro : IAuthorizationFilter
    {
        public const string ATRIBUTO_USUARIO = "codigoUsuario";

        public void OnAuthorization(AuthorizationContext filterContext)
        {
            string ruta = Ruta(filterContext);
            bool esApi = ruta.StartsWith("/api/", StringComparison.OrdinalIgnoreCase);
            bool protegida = esApi || ruta.Equals("/inicio", StringComparison.OrdinalIgnoreCase);
            if (!protegida)
            {
                return;
            }

            var sesion = filterContext.HttpContext.Session;
            string codigoUsuario = sesion == null ? null : sesion[ATRIBUTO_USUARIO] as string;
            if (codigoUsuario == null)
            {
                filterContext.Result = esApi
                    ? (ActionResult)RespuestaJson.Mensaje(401, "Debe iniciar sesion.")
                    : new RedirectResult("~/login?expirada");
                return;
            }

            if (ruta.StartsWith("/api/departamentos", StringComparison.OrdinalIgnoreCase))
            {
                using (var contexto = new SighContexto())
                {
                    var loginServicio = new LoginServicio(new UsuarioRepositorio(contexto));
                    if (!loginServicio.TieneOpcion(codigoUsuario, LoginServicio.OPCION_DEPARTAMENTOS))
                    {
                        filterContext.Result = RespuestaJson.Mensaje(403,
                            "Su perfil no tiene asignada la opcion de departamentos.");
                    }
                }
            }
        }

        /// <summary>Ruta relativa a la aplicacion, por ejemplo "/api/departamentos/D01".</summary>
        public static string Ruta(ControllerContext contexto)
        {
            string ruta = contexto.HttpContext.Request.AppRelativeCurrentExecutionFilePath ?? "~/";
            return "/" + ruta.TrimStart('~', '/');
        }
    }
}
