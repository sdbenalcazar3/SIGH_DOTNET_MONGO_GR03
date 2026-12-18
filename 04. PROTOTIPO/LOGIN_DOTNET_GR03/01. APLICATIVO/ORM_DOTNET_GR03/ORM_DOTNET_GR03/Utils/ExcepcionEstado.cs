using System;
using System.Collections.Generic;

namespace ORM_DOTNET_GR03.Utils
{
    /// <summary>
    /// Error de negocio con su codigo HTTP (400, 404, 409...). Equivale a ResponseStatusException de Spring:
    /// el servicio la lanza y ErroresFiltro la convierte en una respuesta JSON {"mensaje": ...}.
    /// </summary>
    public class ExcepcionEstado : Exception
    {
        public ExcepcionEstado(int estado, string mensaje) : this(estado, mensaje, null)
        {
        }

        public ExcepcionEstado(int estado, string mensaje, IList<string> campos) : base(mensaje)
        {
            Estado = estado;
            Campos = campos;
        }

        public int Estado { get; private set; }

        /// <summary>Campos con error de validacion (solo para respuestas 400 de ModelState).</summary>
        public IList<string> Campos { get; private set; }
    }
}
