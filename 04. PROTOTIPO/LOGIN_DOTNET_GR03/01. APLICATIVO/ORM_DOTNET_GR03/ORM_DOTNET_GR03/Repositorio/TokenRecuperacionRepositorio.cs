using System;
using MongoDB.Driver;
using ORM_DOTNET_GR03.Modelo;

namespace ORM_DOTNET_GR03.Repositorio
{
    /// <summary>
    /// Acceso a la coleccion SETOK_RECUPE (enlaces de recuperacion de clave) en MongoDB.
    /// </summary>
    public class TokenRecuperacionRepositorio : Repositorio<TokenRecuperacion>
    {
        public TokenRecuperacionRepositorio(SighContexto contexto) : base(contexto)
        {
        }

        public TokenRecuperacion BuscarPorToken(string token)
        {
            var registro = Coleccion.Find(t => t.Token == token).FirstOrDefault();
            if (registro != null)
            {
                if (!string.IsNullOrEmpty(registro.CodigoUsuario))
                {
                    registro.Usuario = Contexto.Usuarios.Find(u => u.CodigoUsuario == registro.CodigoUsuario).FirstOrDefault();
                    if (registro.Usuario != null)
                    {
                        Contexto.Rastrear(registro.Usuario);
                    }
                }
                Contexto.Rastrear(registro);
            }
            return registro;
        }

        /// <summary>Solicitudes realizadas por el usuario despues de la fecha indicada.</summary>
        public int ContarPorUsuarioDesde(string codigoUsuario, DateTime desde)
        {
            return (int)Coleccion.CountDocuments(t => t.CodigoUsuario == codigoUsuario && t.FechaCreacion > desde);
        }
    }
}
