using System.Web.Mvc;
using ORM_DOTNET_GR03.Controladores;
using ORM_DOTNET_GR03.Seguridad;

namespace ORM_DOTNET_GR03.Config
{
    /// <summary>
    /// Registra los filtros globales (equivale a WebConfig con addInterceptors en Spring MVC):
    /// SesionFiltro protege /inicio y /api/... y ErroresFiltro devuelve los errores en JSON.
    /// </summary>
    public static class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new SesionFiltro());
            filters.Add(new ErroresFiltro());
        }
    }
}
