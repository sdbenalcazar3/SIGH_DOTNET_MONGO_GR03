using System;
using System.Collections.Generic;
using System.Linq;
using MongoDB.Driver;
using ORM_DOTNET_GR03.Modelo;

namespace ORM_DOTNET_GR03.Repositorio
{
    /// <summary>
    /// Acceso a la coleccion SEUSU_USUARI en MongoDB con las busquedas que utiliza el login.
    /// </summary>
    public class UsuarioRepositorio : Repositorio<Usuario>
    {
        public UsuarioRepositorio(SighContexto contexto) : base(contexto)
        {
        }

        /// <summary>Busca por SEUSU_USUARI sin distinguir mayusculas.</summary>
        public Usuario BuscarPorNombreUsuario(string nombreUsuario)
        {
            if (string.IsNullOrEmpty(nombreUsuario)) return null;
            string valor = nombreUsuario.ToLowerInvariant();
            var usuario = Coleccion.Find(FilterDefinition<Usuario>.Empty).ToList()
                .FirstOrDefault(u => u.NombreUsuario != null && u.NombreUsuario.ToLowerInvariant() == valor);
            if (usuario != null)
            {
                CargarEstado(usuario);
                Contexto.Rastrear(usuario);
            }
            return usuario;
        }

        /// <summary>Carga el estado (SEEST_ESTADO) de un usuario obtenido con BuscarPorId.</summary>
        public void CargarEstado(Usuario usuario)
        {
            if (usuario == null || string.IsNullOrEmpty(usuario.CodigoEstado)) return;
            usuario.Estado = Contexto.Estados.Find(e => e.CodigoEstado == usuario.CodigoEstado).FirstOrDefault();
        }

        /// <summary>Primer usuario cuya persona tiene el correo indicado (PEPER_CORREO).</summary>
        public Usuario BuscarPrimeroPorCorreoPersona(string correo)
        {
            if (string.IsNullOrEmpty(correo)) return null;
            string valor = correo.ToLowerInvariant();
            var personas = Contexto.Personas.Find(FilterDefinition<Persona>.Empty).ToList()
                .Where(p => p.Correo != null && p.Correo.ToLowerInvariant() == valor)
                .ToDictionary(p => p.CodigoPersona);
            if (personas.Count == 0) return null;

            var usuario = Coleccion.Find(FilterDefinition<Usuario>.Empty).ToList()
                .Where(u => u.CodigoPersona != null && personas.ContainsKey(u.CodigoPersona))
                .OrderBy(u => u.CodigoUsuario)
                .FirstOrDefault();
            if (usuario != null)
            {
                usuario.Persona = personas[usuario.CodigoPersona];
                CargarEstado(usuario);
                Contexto.Rastrear(usuario);
            }
            return usuario;
        }

        /// <summary>Usuario con persona, estado, perfiles asignados y permisos de cada perfil.</summary>
        public Usuario BuscarConDetalle(string codigoUsuario)
        {
            var usuario = Coleccion.Find(u => u.CodigoUsuario == codigoUsuario).FirstOrDefault();
            if (usuario == null) return null;

            CargarEstado(usuario);
            if (!string.IsNullOrEmpty(usuario.CodigoPersona))
            {
                usuario.Persona = Contexto.Personas.Find(p => p.CodigoPersona == usuario.CodigoPersona).FirstOrDefault();
                if (usuario.Persona != null)
                {
                    if (!string.IsNullOrEmpty(usuario.Persona.CodigoDepartamento))
                        usuario.Persona.Departamento = Contexto.Departamentos.Find(d => d.CodigoDepartamento == usuario.Persona.CodigoDepartamento).FirstOrDefault();
                    if (!string.IsNullOrEmpty(usuario.Persona.CodigoCargo))
                        usuario.Persona.Cargo = Contexto.Cargos.Find(c => c.CodigoCargo == usuario.Persona.CodigoCargo).FirstOrDefault();
                }
            }

            var asignaciones = Contexto.UsuPers.Find(a => a.CodigoUsuario == codigoUsuario).ToList();
            var perfiles = Contexto.Perfiles.Find(FilterDefinition<Perfil>.Empty).ToList().ToDictionary(p => p.CodigoPerfil);
            var opciones = Contexto.Opciones.Find(FilterDefinition<Opcion>.Empty).ToList().ToDictionary(o => o.CodigoOpcion);
            var permisosPorPerfil = Contexto.OpcPers.Find(FilterDefinition<OpcPer>.Empty).ToList()
                .GroupBy(op => op.CodigoPerfil)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var asig in asignaciones)
            {
                if (asig.CodigoPerfil != null && perfiles.TryGetValue(asig.CodigoPerfil, out var perfil))
                {
                    perfil.Permisos = permisosPorPerfil.TryGetValue(perfil.CodigoPerfil, out var listaPermisos)
                        ? listaPermisos
                        : new List<OpcPer>();
                    foreach (var perm in perfil.Permisos)
                    {
                        if (perm.CodigoOpcion != null && opciones.TryGetValue(perm.CodigoOpcion, out var opc))
                        {
                            perm.Opcion = opc;
                        }
                    }
                    asig.Perfil = perfil;
                }
            }
            usuario.Asignaciones = asignaciones;
            return usuario;
        }
    }
}
