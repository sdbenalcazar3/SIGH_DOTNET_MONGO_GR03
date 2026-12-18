namespace ORM_DOTNET_GR03.Dto
{
    /// <summary>Datos basicos de una persona que se muestran en la ventana "Ver personal".</summary>
    public class PersonalDepartamento
    {
        public PersonalDepartamento(string codigoPersona, string nombres, string apellidos,
                                    string cargo, string funcion, string correo, bool? activo)
        {
            CodigoPersona = codigoPersona;
            Nombres = nombres;
            Apellidos = apellidos;
            Cargo = cargo;
            Funcion = funcion;
            Correo = correo;
            Activo = activo;
        }

        public string CodigoPersona { get; private set; }
        public string Nombres { get; private set; }
        public string Apellidos { get; private set; }
        public string Cargo { get; private set; }
        public string Funcion { get; private set; }
        public string Correo { get; private set; }
        public bool? Activo { get; private set; }
    }
}
