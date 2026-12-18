using System;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>
    /// Servicio de usuarios (SEUSU_USUARI). Al guardar, si la clave llega en texto plano se almacena
    /// su hash SHA-256 para que el usuario pueda utilizarla en el login.
    /// </summary>
    public class UsuarioServicio : CrudServicio<Usuario>
    {
        public UsuarioServicio(UsuarioRepositorio repositorio) : base(repositorio, u => u.CodigoUsuario)
        {
        }

        public override Usuario Guardar(Usuario usuario)
        {
            if (!string.IsNullOrWhiteSpace(usuario.HashClave) && !SeguridadUtil.EsSha256(usuario.HashClave))
            {
                usuario.HashClave = SeguridadUtil.Sha256(usuario.HashClave);
                usuario.FechaModificacion = DateTime.Now;
            }
            return base.Guardar(usuario);
        }
    }
}
