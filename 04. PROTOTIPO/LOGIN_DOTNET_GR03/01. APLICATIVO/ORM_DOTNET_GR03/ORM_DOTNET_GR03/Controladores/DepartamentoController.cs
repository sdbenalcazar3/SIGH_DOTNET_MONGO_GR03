using System.Web.Mvc;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// API de departamentos (PEDEP_DEPART). SesionFiltro exige sesion (401) y la opcion DEP en el perfil (403).
    /// </summary>
    [RoutePrefix("api/departamentos")]
    public class DepartamentoController : CrudController<Departamento>
    {
        public DepartamentoController()
            : base(contexto => new DepartamentoServicio(new DepartamentoRepositorio(contexto)))
        {
        }

        [HttpGet]
        [Route("")]
        public ActionResult Listar()
        {
            return ListarTodos();
        }

        [HttpGet]
        [Route("{codigo}")]
        public ActionResult Buscar(string codigo)
        {
            return BuscarUno(codigo.ToUpperInvariant());
        }

        [HttpPost]
        [Route("")]
        public ActionResult Guardar(Departamento departamento)
        {
            return GuardarUno(departamento);
        }

        [HttpPut]
        [Route("{codigo}")]
        public ActionResult Actualizar(string codigo, Departamento departamento)
        {
            departamento.CodigoDepartamento = codigo;
            return GuardarUno(departamento);
        }

        [HttpDelete]
        [Route("{codigo}")]
        public ActionResult Eliminar(string codigo)
        {
            return EliminarUno(codigo.ToUpperInvariant());
        }
    }
}
