namespace ORM_DOTNET_GR03.Dto
{
    /// <summary>Fila del listado de departamentos: datos de PEDEP_DEPART mas el total de personal asignado.</summary>
    public class DepartamentoResumen
    {
        public DepartamentoResumen(string codigoDepartamento, string nombre, bool? activo, int personal)
        {
            CodigoDepartamento = codigoDepartamento;
            Nombre = nombre;
            Activo = activo;
            Personal = personal;
        }

        public string CodigoDepartamento { get; private set; }
        public string Nombre { get; private set; }
        public bool? Activo { get; private set; }
        public int Personal { get; private set; }
    }
}
