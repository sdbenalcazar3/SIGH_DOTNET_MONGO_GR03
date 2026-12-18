using System.Linq;
using System.Web.Mvc;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// Consulta de usuarios (SEUSU_USUARI) en /api/usuarios. Requiere sesion (SesionFiltro).
    /// No devuelve el hash de la clave.
    /// </summary>
    [RoutePrefix("api/usuarios")]
    public class UsuarioController : CrudController<Usuario>
    {
        public UsuarioController() : base(contexto => new UsuarioServicio(new UsuarioRepositorio(contexto)))
        {
        }

        [HttpGet]
        [Route("")]
        public ActionResult Listar()
        {
            var usuarios = Servicio.Listar().OrderBy(u => u.CodigoUsuario).Select(u => new
            {
                u.CodigoUsuario,
                u.NombreUsuario,
                u.CodigoPersona,
                u.CodigoEstado,
                u.IntentosFallidos,
                u.BloqueoHasta
            }).ToList();
            return RespuestaJson.Ok(usuarios);
        }
    }
}
