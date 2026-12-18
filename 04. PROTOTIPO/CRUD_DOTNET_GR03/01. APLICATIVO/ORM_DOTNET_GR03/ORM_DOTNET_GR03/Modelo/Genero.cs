using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla PEGEN_GENERO (GENERO) de SIGH_GR3.
    /// </summary>
    [Table("PEGEN_GENERO")]
    public class Genero
    {
        [Key]
        [Column("PEGEN_CODIGO")]
        [StringLength(1)]
        public string CodigoGenero { get; set; }

        [Required]
        [Column("PEGEN_NOMBRE")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Column("PEGEN_ACTIVO")]
        public bool? Activo { get; set; }
    }
}
