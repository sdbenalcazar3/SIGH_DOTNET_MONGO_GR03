using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using ORM_DOTNET_GR03.Dto;
using ORM_DOTNET_GR03.Modelo;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Seguridad;
using ORM_DOTNET_GR03.Servicio;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// Inicio de sesion, panel principal y cierre de sesion (rutas /, /login, /inicio y /logout).
    /// </summary>
    public class LoginController : Controller
    {
        private const string COOKIE_SESION = "ASP.NET_SessionId";

        private readonly SighContexto contexto;
        private readonly LoginServicio loginServicio;

        public LoginController()
        {
            contexto = new SighContexto();
            loginServicio = new LoginServicio(new UsuarioRepositorio(contexto));
        }

        [HttpGet]
        [Route("")]
        [Route("login")]
        public ActionResult MostrarLogin()
        {
            if (Session[SesionFiltro.ATRIBUTO_USUARIO] != null)
            {
                return Redirect("~/inicio");
            }
            // Se descarta cualquier sesion anterior para que el ingreso use un identificador nuevo.
            DescartarSesion();
            return View("Login");
        }

        [HttpPost]
        [Route("login")]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult IniciarSesion(string usuario, string clave)
        {
            LoginServicio.Resultado resultado = loginServicio.Autenticar(usuario, clave);
            switch (resultado.Estado)
            {
                case LoginServicio.EstadoLogin.Correcto:
                    Session.Clear();
                    Session[SesionFiltro.ATRIBUTO_USUARIO] = resultado.Usuario.CodigoUsuario;
                    Session["nombreUsuario"] = resultado.Usuario.NombreUsuario;
                    return Redirect("~/inicio?bienvenida");
                case LoginServicio.EstadoLogin.Bloqueado:
                    ViewBag.Error = "Usuario bloqueado por intentos fallidos. Intente nuevamente en "
                        + resultado.MinutosRestantes + " minuto(s).";
                    break;
                case LoginServicio.EstadoLogin.Inactivo:
                    ViewBag.Error = "El usuario no se encuentra activo.";
                    break;
                default:
                    ViewBag.Error = resultado.IntentosRestantes > 0
                        ? "Usuario o clave incorrectos. Intentos restantes: " + resultado.IntentosRestantes + "."
                        : "Usuario o clave incorrectos.";
                    break;
            }
            ViewBag.Usuario = usuario;
            return View("Login");
        }

        [HttpGet]
        [Route("inicio")]
        [OutputCache(NoStore = true, Duration = 0, Location = OutputCacheLocation.None)]
        public ActionResult Inicio()
        {
            string codigoUsuario = Session[SesionFiltro.ATRIBUTO_USUARIO] as string;
            Usuario usuario = loginServicio.BuscarPorCodigo(codigoUsuario);
            if (usuario == null)
            {
                Session.Abandon();
                return Redirect("~/login");
            }
            var opciones = loginServicio.OpcionesPermitidas(usuario);
            var modelo = new InicioVista
            {
                Usuario = usuario,
                Persona = usuario.Persona,
                Perfiles = loginServicio.PerfilesVigentes(usuario),
                Opciones = opciones,
                PuedeGestionarDepartamentos = opciones.Any(o => LoginServicio.OPCION_DEPARTAMENTOS.Equals(o.CodigoOpcion))
            };
            return View("Inicio", modelo);
        }

        [HttpGet]
        [Route("logout")]
        public ActionResult CerrarSesion()
        {
            Session.Clear();
            DescartarSesion();
            return Redirect("~/login?salida");
        }

        /// <summary>Abandona la sesion actual y elimina su cookie (si existe).</summary>
        private void DescartarSesion()
        {
            if (Request.Cookies[COOKIE_SESION] == null)
            {
                return;
            }
            Session.Abandon();
            Response.Cookies.Add(new HttpCookie(COOKIE_SESION, string.Empty)
            {
                Expires = DateTime.Now.AddDays(-1),
                HttpOnly = true
            });
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                contexto.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
