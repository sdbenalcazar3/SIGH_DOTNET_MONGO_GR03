using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>
    /// Servicio de departamentos (PEDEP_DEPART) usado por la opcion DEP del menu. Hereda de CrudServicio
    /// las operaciones de listar, buscar, guardar y eliminar.
    /// </summary>
    public class DepartamentoServicio : CrudServicio<Departamento>
    {
        public DepartamentoServicio(DepartamentoRepositorio repositorio) : base(repositorio, d => d.CodigoDepartamento)
        {
        }

        public override Departamento Guardar(Departamento departamento)
        {
            departamento.CodigoDepartamento = (departamento.CodigoDepartamento ?? string.Empty).Trim().ToUpperInvariant();
            departamento.Nombre = (departamento.Nombre ?? string.Empty).Trim();
            if (departamento.CodigoDepartamento.Length != 3)
            {
                throw new ExcepcionEstado(400, "El codigo debe tener 3 caracteres, por ejemplo D04.");
            }
            return base.Guardar(departamento);
        }
    }
}
