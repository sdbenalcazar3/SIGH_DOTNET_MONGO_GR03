using System;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Utils;

namespace ORM_DOTNET_GR03.Servicio
{
    /// <summary>
    /// Recuperacion de clave mediante un enlace temporal enviado al correo de la persona (PEPER_CORREO).
    /// Si no hay cuenta SMTP configurada, el enlace se escribe en la ventana Salida de Visual Studio.
    /// </summary>
    public class RecuperacionClaveServicio
    {
        private const string ORIGEN = "RecuperacionClaveServicio";
        public const int MINUTOS_VIGENCIA = 30;
        public const int MAX_SOLICITUDES = 3;
        public const int HORAS_VENTANA = 1;

        private static readonly Regex LETRA = new Regex("[A-Za-z]");
        private static readonly Regex NUMERO = new Regex(@"\d");

        private readonly UsuarioRepositorio usuarioRepositorio;
        private readonly TokenRecuperacionRepositorio tokenRepositorio;

        public RecuperacionClaveServicio(UsuarioRepositorio usuarioRepositorio, TokenRecuperacionRepositorio tokenRepositorio)
        {
            this.usuarioRepositorio = usuarioRepositorio;
            this.tokenRepositorio = tokenRepositorio;
        }

        /// <summary>
        /// Genera y envia el enlace. Devuelve false solo cuando se supera el limite de solicitudes; si el correo
        /// no existe tambien devuelve true para no revelar que cuentas estan registradas.
        /// </summary>
        public bool Solicitar(string correo, string urlBase)
        {
            if (string.IsNullOrWhiteSpace(correo))
            {
                return true;
            }
            Usuario usuario = usuarioRepositorio.BuscarPrimeroPorCorreoPersona(correo.Trim());
            if (usuario == null || usuario.Estado == null
                || !LoginServicio.ESTADO_ACTIVO.Equals(usuario.Estado.CodigoEstado, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            int recientes = tokenRepositorio.ContarPorUsuarioDesde(usuario.CodigoUsuario, DateTime.Now.AddHours(-HORAS_VENTANA));
            if (recientes >= MAX_SOLICITUDES)
            {
                return false;
            }
            var token = new TokenRecuperacion
            {
                Token = SeguridadUtil.GenerarToken(),
                CodigoUsuario = usuario.CodigoUsuario,
                FechaCreacion = DateTime.Now,
                Expira = DateTime.Now.AddMinutes(MINUTOS_VIGENCIA),
                Usado = false
            };
            tokenRepositorio.Agregar(token);
            tokenRepositorio.GuardarCambios();
            EnviarCorreo(usuario, urlBase + "/restablecer-clave?token=" + token.Token);
            return true;
        }

        public bool TokenValido(string token)
        {
            return BuscarVigente(token) != null;
        }

        public bool Restablecer(string token, string clave, string confirmacion)
        {
            if (!ClaveValida(clave) || clave != confirmacion)
            {
                return false;
            }
            TokenRecuperacion vigente = BuscarVigente(token);
            if (vigente == null)
            {
                return false;
            }
            Usuario usuario = vigente.Usuario;
            usuario.HashClave = SeguridadUtil.Sha256(clave);
            usuario.IntentosFallidos = 0;
            usuario.BloqueoHasta = null;
            usuario.FechaModificacion = DateTime.Now;
            vigente.Usado = true;
            tokenRepositorio.GuardarCambios();
            return true;
        }

        /// <summary>Minimo 8 caracteres, con al menos una letra y un numero.</summary>
        public static bool ClaveValida(string clave)
        {
            return clave != null && clave.Length >= 8 && LETRA.IsMatch(clave) && NUMERO.IsMatch(clave);
        }

        private TokenRecuperacion BuscarVigente(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return null;
            }
            TokenRecuperacion encontrado = tokenRepositorio.BuscarPorToken(token.Trim());
            if (encontrado == null || encontrado.Usado || encontrado.Expira <= DateTime.Now)
            {
                return null;
            }
            return encontrado;
        }

        private void EnviarCorreo(Usuario usuario, string enlace)
        {
            string destino = usuario.Persona == null ? null : usuario.Persona.Correo;
            string cuenta = Configuracion.Texto("mail:Username", "MAIL_USERNAME", string.Empty);
            if (string.IsNullOrEmpty(cuenta) || string.IsNullOrEmpty(destino))
            {
                Registro.Info(ORIGEN, "SMTP no configurado. Enlace de recuperacion para "
                    + usuario.NombreUsuario + ": " + enlace);
                return;
            }
            try
            {
                using (var mensaje = new MailMessage(cuenta, destino))
                using (var smtp = new SmtpClient(Configuracion.Texto("mail:Host", "MAIL_HOST", "smtp.gmail.com"),
                                                 Configuracion.Entero("mail:Port", "MAIL_PORT", 587)))
                {
                    mensaje.Subject = "SIGH - Recuperacion de clave";
                    mensaje.IsBodyHtml = true;
                    mensaje.Body = CuerpoCorreo(usuario, enlace);
                    smtp.EnableSsl = true;
                    smtp.Credentials = new NetworkCredential(cuenta,
                        Configuracion.Texto("mail:Password", "MAIL_PASSWORD", string.Empty));
                    smtp.Send(mensaje);
                }
            }
            catch (Exception ex)
            {
                Registro.Advertencia(ORIGEN, "No se pudo enviar el correo (" + ex.Message + "). Enlace para "
                    + usuario.NombreUsuario + ": " + enlace);
            }
        }

        private static string CuerpoCorreo(Usuario usuario, string enlace)
        {
            string nombre = usuario.Persona == null ? usuario.NombreUsuario : usuario.Persona.Nombres;
            return string.Format(
                "<div style=\"font-family:Arial,sans-serif;max-width:520px;margin:auto;border:1px solid #d9e2ec;border-radius:8px;overflow:hidden\">"
                + "<div style=\"background:#0f2a43;color:#fff;padding:18px 24px;font-size:18px;font-weight:bold\">MONSTER &middot; SIGH</div>"
                + "<div style=\"padding:24px;color:#243b53;line-height:1.6\">"
                + "<p>Hola {0},</p>"
                + "<p>Se solicito restablecer la clave del usuario <b>{1}</b>. El enlace vence en {2} minutos y solo puede usarse una vez.</p>"
                + "<p style=\"text-align:center;margin:28px 0\"><a href=\"{3}\" style=\"background:#127c78;color:#fff;padding:12px 22px;border-radius:6px;text-decoration:none;font-weight:bold\">Restablecer clave</a></p>"
                + "<p style=\"font-size:12px;color:#627d98\">Si no hiciste esta solicitud, ignora este mensaje.</p>"
                + "</div></div>",
                WebUtilityHtml(nombre), WebUtilityHtml(usuario.NombreUsuario), MINUTOS_VIGENCIA, enlace);
        }

        private static string WebUtilityHtml(string texto)
        {
            return WebUtility.HtmlEncode(texto ?? string.Empty);
        }
    }
}
