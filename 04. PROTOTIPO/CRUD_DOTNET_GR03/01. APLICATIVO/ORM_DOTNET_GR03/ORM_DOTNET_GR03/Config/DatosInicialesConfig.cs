using System;
using System.Linq;
using MongoDB.Driver;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Config
{
    /// <summary>
    /// Prepara la base SIGH_GR3 en MongoDB para el login al iniciar la aplicacion (Application_Start).
    /// Todas las operaciones son idempotentes: si el dato ya existe no se vuelve a crear.
    /// </summary>
    public static class DatosInicialesConfig
    {
        private const string ORIGEN = "DatosInicialesConfig";

        public static void Ejecutar()
        {
            if (!Configuracion.Booleano("login:DatosIniciales", "LOGIN_DATOS_INICIALES", true))
            {
                return;
            }
            try
            {
                using (var contexto = new SighContexto())
                {
                    AsegurarIndicesTokens(contexto);
                    AsignarClavesIniciales(contexto);
                    RegistrarOpcionDepartamentos(contexto);
                }
            }
            catch (Exception ex)
            {
                Registro.Advertencia(ORIGEN, "No se pudieron preparar los datos iniciales en MongoDB: " + ex.GetBaseException().Message);
            }
        }

        private static void AsegurarIndicesTokens(SighContexto contexto)
        {
            var idxToken = new CreateIndexModel<TokenRecuperacion>(
                Builders<TokenRecuperacion>.IndexKeys.Ascending(t => t.Token),
                new CreateIndexOptions { Unique = true, Name = "AK_SETOK_TOKEN" });
            var idxUsuario = new CreateIndexModel<TokenRecuperacion>(
                Builders<TokenRecuperacion>.IndexKeys.Ascending(t => t.CodigoUsuario),
                new CreateIndexOptions { Name = "IX_SETOK_SEUSU" });
            contexto.TokensRecuperacion.Indexes.CreateMany(new[] { idxToken, idxUsuario });
        }

        private static void AsignarClavesIniciales(SighContexto contexto)
        {
            string hashInicial = SeguridadUtil.Sha256(Configuracion.Texto("login:ClaveInicial", "LOGIN_CLAVE_INICIAL", "Sigh2026"));
            var usuarios = contexto.Usuarios.Find(FilterDefinition<Usuario>.Empty).ToList();
            foreach (Usuario usuario in usuarios)
            {
                if (!SeguridadUtil.EsSha256(usuario.HashClave))
                {
                    usuario.HashClave = hashInicial;
                    usuario.IntentosFallidos = 0;
                    usuario.BloqueoHasta = null;
                    usuario.FechaModificacion = DateTime.Now;
                    contexto.Usuarios.ReplaceOne(u => u.CodigoUsuario == usuario.CodigoUsuario, usuario);
                    Registro.Info(ORIGEN, "Clave inicial asignada al usuario " + usuario.NombreUsuario);
                }
            }
        }

        private static void RegistrarOpcionDepartamentos(SighContexto contexto)
        {
            Estado activo = contexto.Estados.Find(e => e.CodigoEstado == LoginServicio.ESTADO_ACTIVO).FirstOrDefault();
            Sistema sistema = contexto.Sistemas.Find(s => s.Activo == true).ToList()
                .OrderBy(s => s.CodigoSistema).FirstOrDefault();
            if (activo == null || sistema == null)
            {
                Registro.Advertencia(ORIGEN, "No existe el estado A o un sistema activo; no se registra la opcion DEP");
                return;
            }
            Opcion opcion = contexto.Opciones.Find(o => o.CodigoOpcion == LoginServicio.OPCION_DEPARTAMENTOS).FirstOrDefault();
            if (opcion == null)
            {
                opcion = new Opcion
                {
                    CodigoOpcion = LoginServicio.OPCION_DEPARTAMENTOS,
                    Nombre = "Departamentos",
                    Modulo = "Personal",
                    Operacion = "Mantenimiento",
                    Descripcion = "Consulta, registro, edicion y eliminacion de departamentos",
                    Activo = true,
                    CodigoSistema = sistema.CodigoSistema,
                    CodigoEstado = activo.CodigoEstado
                };
                contexto.Opciones.InsertOne(opcion);
            }
            bool yaConcedida = contexto.OpcPers.Find(p => p.CodigoOpcion == LoginServicio.OPCION_DEPARTAMENTOS).Limit(1).Any();
            if (yaConcedida)
            {
                return;
            }
            UsuPer asignacion = contexto.UsuPers.Find(a => a.Vigente == true && a.Hasta == null).ToList()
                .OrderBy(a => a.CodigoAsignacion)
                .FirstOrDefault();
            if (asignacion == null)
            {
                Registro.Advertencia(ORIGEN, "No hay asignaciones usuario-perfil vigentes; la opcion DEP queda sin conceder");
                return;
            }
            contexto.OpcPers.InsertOne(new OpcPer
            {
                CodigoPermiso = SiguienteCodigoPermiso(contexto),
                Ambito = "Mantenimiento de departamentos desde el login",
                Vigente = true,
                Desde = DateTime.Now,
                CodigoPerfil = asignacion.CodigoPerfil,
                CodigoOpcion = opcion.CodigoOpcion,
                CodigoConcedidoPor = asignacion.CodigoUsuario
            });
            Registro.Info(ORIGEN, "Opcion DEP concedida al perfil " + asignacion.CodigoPerfil);
        }

        private static string SiguienteCodigoPermiso(SighContexto contexto)
        {
            int numero = 1;
            string codigo;
            do
            {
                codigo = "OPL" + (numero++).ToString("000");
            }
            while (contexto.OpcPers.Find(p => p.CodigoPermiso == codigo).Limit(1).Any());
            return codigo;
        }
    }
}
