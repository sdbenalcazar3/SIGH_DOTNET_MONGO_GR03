using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using ORM_DOTNET_GR03.Dto;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>
    /// Reglas del CRUD de departamentos (PEDEP_DEPART). Hereda de CrudServicio las operaciones generales
    /// y agrega el resumen con el personal, la consulta del personal y las validaciones.
    /// </summary>
    public class DepartamentoServicio : CrudServicio<Departamento>
    {
        private static readonly Regex FORMATO_CODIGO = new Regex("^[A-Z0-9]{3}$");
        private static readonly Regex ESPACIOS = new Regex(@"\s+");
        private static readonly Regex DIGITO = new Regex(@"\d");

        private readonly DepartamentoRepositorio repositorio;
        private readonly PersonaRepositorio personaRepositorio;

        public DepartamentoServicio(DepartamentoRepositorio repositorio, PersonaRepositorio personaRepositorio)
            : base(repositorio, d => d.CodigoDepartamento)
        {
            this.repositorio = repositorio;
            this.personaRepositorio = personaRepositorio;
        }

        /// <summary>Listado para la tabla del CRUD con el numero de personas de cada departamento.</summary>
        public List<DepartamentoResumen> ListarResumen()
        {
            return repositorio.ListarTodos()
                .OrderBy(d => d.CodigoDepartamento)
                .Select(d => new DepartamentoResumen(d.CodigoDepartamento, d.Nombre, d.Activo,
                    personaRepositorio.ContarPorDepartamento(d.CodigoDepartamento)))
                .ToList();
        }

        /// <summary>Personal asignado (PEPER_PERSON) al departamento indicado.</summary>
        public List<PersonalDepartamento> Personal(string codigo)
        {
            Buscar(codigo);
            return personaRepositorio.ListarPorDepartamentoOrdenadoPorApellidos(codigo)
                .Select(p => new PersonalDepartamento(p.CodigoPersona, p.Nombres, p.Apellidos,
                    p.Cargo == null ? null : p.Cargo.Nombre, p.Funcion, p.Correo, p.Activo))
                .ToList();
        }

        /// <summary>Registro nuevo: responde 409 si el codigo ya existe.</summary>
        public Departamento Registrar(Departamento departamento)
        {
            Normalizar(departamento);
            if (repositorio.Existe(departamento.CodigoDepartamento))
            {
                throw new ExcepcionEstado(409, "Ya existe un departamento con el codigo "
                    + departamento.CodigoDepartamento + ".");
            }
            return Guardar(departamento);
        }

        /// <summary>Edicion: el codigo de la ruta manda sobre el del cuerpo.</summary>
        public Departamento Actualizar(string codigo, Departamento departamento)
        {
            Buscar(codigo);
            departamento.CodigoDepartamento = codigo;
            Normalizar(departamento);
            return Guardar(departamento);
        }

        /// <summary>No se elimina un departamento con personal: se sugiere marcarlo como inactivo.</summary>
        public override void Eliminar(string codigo)
        {
            Buscar(codigo);
            int personal = personaRepositorio.ContarPorDepartamento(codigo);
            if (personal > 0)
            {
                throw new ExcepcionEstado(409, "El departamento tiene " + personal
                    + " persona(s) asignada(s). Puede marcarlo como inactivo.");
            }
            base.Eliminar(codigo);
        }

        private void Normalizar(Departamento departamento)
        {
            string codigo = (departamento.CodigoDepartamento ?? string.Empty).Trim().ToUpperInvariant();
            if (!FORMATO_CODIGO.IsMatch(codigo))
            {
                throw new ExcepcionEstado(400, "El codigo debe tener 3 letras o numeros, por ejemplo D04.");
            }
            departamento.CodigoDepartamento = codigo;
            departamento.Nombre = ESPACIOS.Replace((departamento.Nombre ?? string.Empty).Trim(), " ");
            if (departamento.Nombre.Length < 3)
            {
                throw new ExcepcionEstado(400, "El nombre debe tener al menos 3 caracteres.");
            }
            if (DIGITO.IsMatch(departamento.Nombre))
            {
                throw new ExcepcionEstado(400, "El nombre del departamento no debe contener numeros.");
            }
            string nombre = departamento.Nombre.ToLower();
            bool nombreRepetido = repositorio.Consultar()
                .Any(item => item.Nombre.ToLower() == nombre && item.CodigoDepartamento != codigo);
            if (nombreRepetido)
            {
                throw new ExcepcionEstado(409, "Ya existe un departamento con ese nombre.");
            }
        }
    }
}
