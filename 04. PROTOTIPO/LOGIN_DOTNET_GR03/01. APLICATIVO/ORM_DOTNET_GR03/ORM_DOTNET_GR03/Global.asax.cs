using System.Web;
using System.Web.Mvc;
using System.Web.Routing;
using ORM_DOTNET_GR03.Config;

namespace ORM_DOTNET_GR03
{
    /// <summary>
    /// Punto de entrada de la aplicacion (equivale a OrmJavaGr03Application en Spring Boot).
    /// </summary>
    public class MvcApplication : HttpApplication
    {
        protected void Application_Start()
        {
            MvcHandler.DisableMvcResponseHeader = true;
            ViewEngines.Engines.Clear();
            ViewEngines.Engines.Add(new RazorViewEngine());

            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            DatosInicialesConfig.Ejecutar();
        }
    }
}
