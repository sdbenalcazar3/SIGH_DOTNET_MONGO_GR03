using System;
using System.Collections.Generic;
using System.Linq;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>
    /// Logica del inicio de sesion sobre la tabla SEUSU_USUARI del SIGH.
    /// Valida la clave con SHA-256, el estado del usuario y el bloqueo por intentos fallidos.
    /// </summary>
    public class LoginServicio
    {
        public const int MAX_INTENTOS = 3;
        public const int MINUTOS_BLOQUEO = 5;
        public const string ESTADO_ACTIVO = "A";
        public const string OPCION_DEPARTAMENTOS = "DEP";

        private readonly UsuarioRepositorio usuarioRepositorio;

        public LoginServicio(UsuarioRepositorio usuarioRepositorio)
        {
            this.usuarioRepositorio = usuarioRepositorio;
        }

        public enum EstadoLogin
        {
            Correcto,
            CredencialesInvalidas,
            Bloqueado,
            Inactivo
        }

        /// <summary>Resultado de la autenticacion (equivale al record Resultado de Java).</summary>
        public class Resultado
        {
            public Resultado(EstadoLogin estado, Usuario usuario, long minutosRestantes, int intentosRestantes)
            {
                Estado = estado;
                Usuario = usuario;
                MinutosRestantes = minutosRestantes;
                IntentosRestantes = intentosRestantes;
            }

            public EstadoLogin Estado { get; private set; }
            public Usuario Usuario { get; private set; }
            public long MinutosRestantes { get; private set; }
            public int IntentosRestantes { get; private set; }

            public static Resultado De(EstadoLogin estado)
            {
                return new Resultado(estado, null, 0, 0);
            }
        }

        public Resultado Autenticar(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(clave))
            {
                return Resultado.De(EstadoLogin.CredencialesInvalidas);
            }
            Usuario usuario = BuscarUsuario(nombreUsuario.Trim());
            if (usuario == null)
            {
                return Resultado.De(EstadoLogin.CredencialesInvalidas);
            }
            DateTime ahora = DateTime.Now;
            if (usuario.BloqueoHasta.HasValue && usuario.BloqueoHasta.Value > ahora)
            {
                long minutos = Math.Max(1, (long)(usuario.BloqueoHasta.Value - ahora).TotalMinutes + 1);
                return new Resultado(EstadoLogin.Bloqueado, null, minutos, 0);
            }
            if (!SeguridadUtil.MismoHash(SeguridadUtil.Sha256(clave), usuario.HashClave))
            {
                int intentos = usuario.IntentosFallidos + 1;
                if (intentos >= MAX_INTENTOS)
                {
                    usuario.IntentosFallidos = 0;
                    usuario.BloqueoHasta = ahora.AddMinutes(MINUTOS_BLOQUEO);
                    usuarioRepositorio.GuardarCambios();
                    return new Resultado(EstadoLogin.Bloqueado, null, MINUTOS_BLOQUEO, 0);
                }
                usuario.IntentosFallidos = intentos;
                usuarioRepositorio.GuardarCambios();
                return new Resultado(EstadoLogin.CredencialesInvalidas, null, 0, MAX_INTENTOS - intentos);
            }
            if (usuario.Estado == null
                || !ESTADO_ACTIVO.Equals(usuario.Estado.CodigoEstado, StringComparison.OrdinalIgnoreCase))
            {
                return Resultado.De(EstadoLogin.Inactivo);
            }
            usuario.IntentosFallidos = 0;
            usuario.BloqueoHasta = null;
            usuarioRepositorio.GuardarCambios();
            return new Resultado(EstadoLogin.Correcto, usuario, 0, MAX_INTENTOS);
        }

        /// <summary>Se acepta el nombre de usuario (SEUSU_USUARI) o el codigo (SEUSU_CODIGO).</summary>
        private Usuario BuscarUsuario(string valor)
        {
            Usuario porNombre = usuarioRepositorio.BuscarPorNombreUsuario(valor);
            if (porNombre != null)
            {
                return porNombre;
            }
            Usuario porCodigo = usuarioRepositorio.BuscarPorId(valor.ToUpperInvariant());
            if (porCodigo != null)
            {
                usuarioRepositorio.CargarEstado(porCodigo);
            }
            return porCodigo;
        }

        /// <summary>Usuario con su persona, perfiles y permisos.</summary>
        public Usuario BuscarPorCodigo(string codigoUsuario)
        {
            return string.IsNullOrEmpty(codigoUsuario) ? null : usuarioRepositorio.BuscarConDetalle(codigoUsuario);
        }

        /// <summary>Perfiles asignados al usuario que siguen vigentes.</summary>
        public List<Perfil> PerfilesVigentes(string codigoUsuario)
        {
            return PerfilesVigentes(BuscarPorCodigo(codigoUsuario));
        }

        /// <summary>
        /// Opciones habilitadas para el usuario: usuario -> perfiles vigentes -> permisos vigentes -> opcion activa.
        /// </summary>
        public List<Opcion> OpcionesPermitidas(string codigoUsuario)
        {
            return OpcionesPermitidas(BuscarPorCodigo(codigoUsuario));
        }

        public bool TieneOpcion(string codigoUsuario, string codigoOpcion)
        {
            return OpcionesPermitidas(codigoUsuario)
                .Any(o => codigoOpcion.Equals(o.CodigoOpcion, StringComparison.OrdinalIgnoreCase));
        }

        public List<Perfil> PerfilesVigentes(Usuario usuario)
        {
            if (usuario == null)
            {
                return new List<Perfil>();
            }
            var perfiles = new Dictionary<string, Perfil>();
            foreach (UsuPer asignacion in usuario.Asignaciones.Where(AsignacionVigente))
            {
                Perfil perfil = asignacion.Perfil;
                if (perfil != null && perfil.Activo == true && !perfiles.ContainsKey(perfil.CodigoPerfil))
                {
                    perfiles.Add(perfil.CodigoPerfil, perfil);
                }
            }
            return perfiles.Values.ToList();
        }

        public List<Opcion> OpcionesPermitidas(Usuario usuario)
        {
            var opciones = new Dictionary<string, Opcion>();
            foreach (Perfil perfil in PerfilesVigentes(usuario))
            {
                foreach (OpcPer permiso in perfil.Permisos)
                {
                    Opcion opcion = permiso.Opcion;
                    if (PermisoVigente(permiso) && opcion != null && opcion.Activo == true
                        && !opciones.ContainsKey(opcion.CodigoOpcion))
                    {
                        opciones.Add(opcion.CodigoOpcion, opcion);
                    }
                }
            }
            return opciones.Values.OrderBy(o => o.Modulo).ThenBy(o => o.Nombre).ToList();
        }

        private static bool AsignacionVigente(UsuPer asignacion)
        {
            return asignacion.Vigente == true && EnRango(asignacion.Desde, asignacion.Hasta);
        }

        private static bool PermisoVigente(OpcPer permiso)
        {
            return permiso.Vigente == true && EnRango(permiso.Desde, permiso.Hasta);
        }

        private static bool EnRango(DateTime desde, DateTime? hasta)
        {
            DateTime ahora = DateTime.Now;
            return desde <= ahora && (!hasta.HasValue || hasta.Value > ahora);
        }
    }
}
