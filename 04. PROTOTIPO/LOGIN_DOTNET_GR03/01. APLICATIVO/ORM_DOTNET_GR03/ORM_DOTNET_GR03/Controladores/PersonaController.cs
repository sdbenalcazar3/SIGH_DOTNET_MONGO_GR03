using System.Linq;
using System.Web.Mvc;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// Consulta del personal (PEPER_PERSON) en /api/empleados. Requiere sesion (SesionFiltro).
    /// </summary>
    [RoutePrefix("api/empleados")]
    public class PersonaController : CrudController<Persona>
    {
        private readonly PersonaServicio servicio;

        public PersonaController() : base(contexto => new PersonaServicio(new PersonaRepositorio(contexto)))
        {
            servicio = (PersonaServicio)Servicio;
        }

        [HttpGet]
        [Route("")]
        public ActionResult Listar()
        {
            var personas = servicio.ListarConDepartamento().Select(p => new
            {
                p.CodigoPersona,
                p.Nombres,
                p.Apellidos,
                p.Funcion,
                p.Correo,
                p.Activo,
                Departamento = p.Departamento == null ? null : new { p.Departamento.CodigoDepartamento, p.Departamento.Nombre },
                Cargo = p.Cargo == null ? null : p.Cargo.Nombre
            }).ToList();
            return RespuestaJson.Ok(personas);
        }
    }
}
