using System.Collections.Generic;
using System.Linq;
using MongoDB.Driver;
using ORM_DOTNET_GR03.Modelo;

namespace ORM_DOTNET_GR03.Repositorio
{
    /// <summary>
    /// Acceso a la coleccion PEPER_PERSON (personal del hospital) en MongoDB.
    /// </summary>
    public class PersonaRepositorio : Repositorio<Persona>
    {
        public PersonaRepositorio(SighContexto contexto) : base(contexto)
        {
        }

        /// <summary>Personal asignado a un departamento, con su cargo, ordenado por apellidos.</summary>
        public List<Persona> ListarPorDepartamentoOrdenadoPorApellidos(string codigoDepartamento)
        {
            var personas = Coleccion.Find(p => p.CodigoDepartamento == codigoDepartamento)
                .ToList()
                .OrderBy(p => p.Apellidos)
                .ToList();
            var cargos = Contexto.Cargos.Find(FilterDefinition<Cargo>.Empty).ToList()
                .ToDictionary(c => c.CodigoCargo);
            foreach (var p in personas)
            {
                if (p.CodigoCargo != null && cargos.TryGetValue(p.CodigoCargo, out var cargo))
                {
                    p.Cargo = cargo;
                }
            }
            return personas;
        }

        public int ContarPorDepartamento(string codigoDepartamento)
        {
            return (int)Coleccion.CountDocuments(p => p.CodigoDepartamento == codigoDepartamento);
        }

        /// <summary>Personas con su departamento y cargo, para la API /api/empleados.</summary>
        public List<Persona> ListarConDepartamento()
        {
            var personas = Coleccion.Find(FilterDefinition<Persona>.Empty).ToList()
                .OrderBy(p => p.CodigoPersona)
                .ToList();
            var departamentos = Contexto.Departamentos.Find(FilterDefinition<Departamento>.Empty).ToList()
                .ToDictionary(d => d.CodigoDepartamento);
            var cargos = Contexto.Cargos.Find(FilterDefinition<Cargo>.Empty).ToList()
                .ToDictionary(c => c.CodigoCargo);
            foreach (var p in personas)
            {
                if (p.CodigoDepartamento != null && departamentos.TryGetValue(p.CodigoDepartamento, out var dep))
                {
                    p.Departamento = dep;
                }
                if (p.CodigoCargo != null && cargos.TryGetValue(p.CodigoCargo, out var cargo))
                {
                    p.Cargo = cargo;
                }
            }
            return personas;
        }
    }
}
