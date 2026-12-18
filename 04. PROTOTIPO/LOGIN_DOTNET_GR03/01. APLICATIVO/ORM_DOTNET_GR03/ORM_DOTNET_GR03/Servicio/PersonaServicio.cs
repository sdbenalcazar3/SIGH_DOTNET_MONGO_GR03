using System.Collections.Generic;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>Servicio de personas (PEPER_PERSON) usado por la API /api/empleados.</summary>
    public class PersonaServicio : CrudServicio<Persona>
    {
        private readonly PersonaRepositorio repositorio;

        public PersonaServicio(PersonaRepositorio repositorio) : base(repositorio, p => p.CodigoPersona)
        {
            this.repositorio = repositorio;
        }

        public List<Persona> ListarConDepartamento()
        {
            return repositorio.ListarConDepartamento();
        }
    }
}
