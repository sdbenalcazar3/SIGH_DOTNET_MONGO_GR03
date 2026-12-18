using System;
using System.Web.Mvc;
using ORM_DOTNET_GR03.Repositorio;
using ORM_DOTNET_GR03.Servicio;

namespace ORM_DOTNET_GR03.Controladores
{
    /// <summary>
    /// Pantallas de recuperacion de clave: solicitud del enlace (/recuperar-clave) y registro de la
    /// nueva clave (/restablecer-clave).
    /// </summary>
    public class RecuperacionClaveController : Controller
    {
        private readonly SighContexto contexto;
        private readonly RecuperacionClaveServicio recuperacionServicio;

        public RecuperacionClaveController()
        {
            contexto = new SighContexto();
            recuperacionServicio = new RecuperacionClaveServicio(
                new UsuarioRepositorio(contexto), new TokenRecuperacionRepositorio(contexto));
        }

        [HttpGet]
        [Route("recuperar-clave")]
        public ActionResult MostrarSolicitud()
        {
            return View("RecuperarClave");
        }

        [HttpPost]
        [Route("recuperar-clave")]
        [ValidateAntiForgeryToken]
        public ActionResult Solicitar(string correo)
        {
            string urlBase = Request.Url.GetLeftPart(UriPartial.Authority) + Url.Content("~/").TrimEnd('/');
            if (!recuperacionServicio.Solicitar(correo, urlBase))
            {
                ViewBag.Error = "Se alcanzo el limite de solicitudes. Intente nuevamente en una hora.";
            }
            else
            {
                ViewBag.Mensaje = "Si el correo pertenece a un usuario activo, recibira un enlace para restablecer la clave.";
            }
            return View("RecuperarClave");
        }

        [HttpGet]
        [Route("restablecer-clave")]
        public ActionResult MostrarRestablecer(string token)
        {
            ViewBag.Token = token;
            ViewBag.TokenValido = recuperacionServicio.TokenValido(token);
            return View("RestablecerClave");
        }

        [HttpPost]
        [Route("restablecer-clave")]
        [ValidateAntiForgeryToken]
        [ValidateInput(false)]
        public ActionResult Restablecer(string token, string clave, string confirmacion)
        {
            if (!RecuperacionClaveServicio.ClaveValida(clave))
            {
                ViewBag.Error = "La clave debe tener minimo 8 caracteres, con letras y numeros.";
            }
            else if (clave != confirmacion)
            {
                ViewBag.Error = "Las claves no coinciden.";
            }
            else if (recuperacionServicio.Restablecer(token, clave, confirmacion))
            {
                return Redirect("~/login?restablecida");
            }
            else
            {
                ViewBag.Error = "El enlace ya fue usado o vencio. Solicite uno nuevo.";
            }
            ViewBag.Token = token;
            ViewBag.TokenValido = recuperacionServicio.TokenValido(token);
            return View("RestablecerClave");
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
