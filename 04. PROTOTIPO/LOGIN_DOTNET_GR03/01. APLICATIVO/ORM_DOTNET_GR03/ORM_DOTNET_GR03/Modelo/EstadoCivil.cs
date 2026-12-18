using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla PEEST_ESTADO (ESTADO_CIVIL) de SIGH_GR3.
    /// </summary>
    [Table("PEEST_ESTADO")]
    public class EstadoCivil
    {
        [Key]
        [Column("PEEST_CODIGO")]
        [StringLength(1)]
        public string CodigoEstadoCivil { get; set; }

        [Required]
        [Column("PEEST_NOMBRE")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Column("PEEST_ACTIVO")]
        public bool? Activo { get; set; }
    }
}
