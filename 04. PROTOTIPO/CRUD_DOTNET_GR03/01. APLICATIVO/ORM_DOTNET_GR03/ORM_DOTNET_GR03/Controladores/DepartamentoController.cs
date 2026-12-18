using System.Web.Mvc;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// CRUD de departamentos (PEDEP_DEPART). Las rutas estan protegidas por SesionFiltro:
    /// sin sesion responden 401 y sin la opcion DEP responden 403.
    /// GET    /api/departamentos                    listar
    /// GET    /api/departamentos/resumen            listar con total de personal
    /// GET    /api/departamentos/{codigo}           buscar
    /// GET    /api/departamentos/{codigo}/personal  personal asignado
    /// POST   /api/departamentos                    registrar
    /// PUT    /api/departamentos/{codigo}           actualizar
    /// DELETE /api/departamentos/{codigo}           eliminar
    /// </summary>
    [RoutePrefix("api/departamentos")]
    public class DepartamentoController : CrudController<Departamento>
    {
        private readonly DepartamentoServicio servicio;

        public DepartamentoController()
            : base(contexto => new DepartamentoServicio(new DepartamentoRepositorio(contexto), new PersonaRepositorio(contexto)))
        {
            servicio = (DepartamentoServicio)Servicio;
        }

        [HttpGet]
        [Route("")]
        public ActionResult Listar()
        {
            return ListarTodos();
        }

        [HttpGet]
        [Route("resumen")]
        public ActionResult Resumen()
        {
            return RespuestaJson.Ok(servicio.ListarResumen());
        }

        [HttpGet]
        [Route("{codigo}")]
        public ActionResult Buscar(string codigo)
        {
            return BuscarUno(codigo.ToUpperInvariant());
        }

        [HttpGet]
        [Route("{codigo}/personal")]
        public ActionResult Personal(string codigo)
        {
            return RespuestaJson.Ok(servicio.Personal(codigo.ToUpperInvariant()));
        }

        /// <summary>Registro nuevo: responde 409 si el codigo ya existe.</summary>
        [HttpPost]
        [Route("")]
        public ActionResult Guardar(Departamento departamento)
        {
            ValidarModelo();
            return RespuestaJson.Ok(servicio.Registrar(departamento));
        }

        /// <summary>Edicion: el codigo de la ruta manda sobre el del cuerpo.</summary>
        [HttpPut]
        [Route("{codigo}")]
        public ActionResult Actualizar(string codigo, Departamento departamento)
        {
            ValidarModelo();
            return RespuestaJson.Ok(servicio.Actualizar(codigo.ToUpperInvariant(), departamento));
        }

        [HttpDelete]
        [Route("{codigo}")]
        public ActionResult Eliminar(string codigo)
        {
            return EliminarUno(codigo.ToUpperInvariant());
        }
    }
}
