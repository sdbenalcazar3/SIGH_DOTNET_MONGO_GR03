using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SEEST_ESTADO (ESTADO) de SIGH_GR3.
    /// </summary>
    [Table("SEEST_ESTADO")]
    public class Estado
    {
        [Key]
        [Column("SEEST_CODIGO")]
        [StringLength(1)]
        public string CodigoEstado { get; set; }

        [Required]
        [Column("SEEST_NOMBRE")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Column("SEEST_ACTIVO")]
        public bool? Activo { get; set; }
    }
}
