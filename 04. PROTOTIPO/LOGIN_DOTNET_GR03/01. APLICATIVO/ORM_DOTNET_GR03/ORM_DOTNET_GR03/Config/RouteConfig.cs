using System.Web.Mvc;
using System.Web.Routing;

namespace ORM_DOTNET_GR03.Config
{
    /// <summary>
    /// Las rutas se declaran en cada controlador con [Route] y [RoutePrefix] (enrutamiento por atributos),
    /// por ejemplo /login, /inicio y /api/departamentos/{codigo}.
    /// </summary>
    public static class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            routes.LowercaseUrls = true;
            routes.MapMvcAttributeRoutes();
        }
    }
}
