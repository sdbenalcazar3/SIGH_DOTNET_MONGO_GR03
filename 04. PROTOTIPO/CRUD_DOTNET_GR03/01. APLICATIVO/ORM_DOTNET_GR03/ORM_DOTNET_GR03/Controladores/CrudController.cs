using System;
using System.Linq;
using System.Web.Mvc;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// Base de los controladores REST del SIGH. Crea el contexto de Entity Framework de la peticion,
    /// el servicio de la entidad y ofrece las respuestas comunes del CRUD (listar, buscar, guardar, eliminar).
    /// ASP.NET MVC exige que el nombre de la clase termine en "Controller".
    /// </summary>
    public abstract class CrudController<T> : Controller where T : class
    {
        protected readonly SighContexto Contexto;

        protected CrudController(Func<SighContexto, CrudServicio<T>> crearServicio)
        {
            Contexto = new SighContexto();
            Servicio = crearServicio(Contexto);
        }

        protected CrudServicio<T> Servicio { get; private set; }

        protected ActionResult ListarTodos()
        {
            return RespuestaJson.Ok(Servicio.Listar());
        }

        protected ActionResult BuscarUno(string codigo)
        {
            return RespuestaJson.Ok(Servicio.Buscar(codigo));
        }

        protected ActionResult GuardarUno(T entidad)
        {
            ValidarModelo();
            return RespuestaJson.Ok(Servicio.Guardar(entidad));
        }

        protected ActionResult EliminarUno(string codigo)
        {
            Servicio.Eliminar(codigo);
            return RespuestaJson.SinContenido();
        }

        /// <summary>Revisa las anotaciones [Required] y [StringLength] del JSON recibido (400 si fallan).</summary>
        protected void ValidarModelo()
        {
            if (ModelState.IsValid)
            {
                return;
            }
            var campos = ModelState.Where(e => e.Value.Errors.Count > 0)
                .Select(e => e.Key.Contains(".") ? e.Key.Substring(e.Key.LastIndexOf('.') + 1) : e.Key)
                .Select(c => c.Length == 0 ? c : char.ToLowerInvariant(c[0]) + c.Substring(1))
                .Distinct().OrderBy(c => c).ToList();
            throw new ExcepcionEstado(400, "Revise los campos obligatorios y sus longitudes.", campos);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Contexto.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
