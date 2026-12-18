using System.Collections.Generic;
using ORM_DOTNET_GR03.Modelo;

namespace ORM_DOTNET_GR03.Dto
{
    /// <summary>Datos que LoginController envia a la vista Inicio.cshtml.</summary>
    public class InicioVista
    {
        public Usuario Usuario { get; set; }
        public Persona Persona { get; set; }
        public List<Perfil> Perfiles { get; set; }
        public List<Opcion> Opciones { get; set; }
        public bool PuedeGestionarDepartamentos { get; set; }
    }
}
