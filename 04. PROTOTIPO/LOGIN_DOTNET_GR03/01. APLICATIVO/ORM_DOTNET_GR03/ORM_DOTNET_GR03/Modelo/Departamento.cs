using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla PEDEP_DEPART (DEPARTAMENTO) de SIGH_GR3.
    /// Las anotaciones de validacion se revisan al recibir el JSON del CRUD (ModelState).
    /// </summary>
    [Table("PEDEP_DEPART")]
    public class Departamento
    {
        [Key]
        [Column("PEDEP_CODIGO")]
        [Required(ErrorMessage = "El codigo es obligatorio.")]
        [StringLength(3)]
        public string CodigoDepartamento { get; set; }

        [Column("PEDEP_NOMBRE")]
        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Column("PEDEP_ACTIVO")]
        [Required(ErrorMessage = "El estado es obligatorio.")]
        public bool? Activo { get; set; }
    }
}
