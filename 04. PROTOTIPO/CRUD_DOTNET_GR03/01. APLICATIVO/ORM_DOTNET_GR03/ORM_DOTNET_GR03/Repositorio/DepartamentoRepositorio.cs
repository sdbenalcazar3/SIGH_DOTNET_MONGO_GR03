using ORM_DOTNET_GR03.Modelo;

namespace ORM_DOTNET_GR03.Repositorio
{
    /// <summary>
    /// Acceso a PEDEP_DEPART. Hereda del repositorio generico las operaciones de listar, buscar,
    /// agregar, eliminar y guardar.
    /// </summary>
    public class DepartamentoRepositorio : Repositorio<Departamento>
    {
        public DepartamentoRepositorio(SighContexto contexto) : base(contexto)
        {
        }
    }
}
