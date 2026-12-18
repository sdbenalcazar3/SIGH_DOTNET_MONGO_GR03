using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SESIS_SISTEM (SISTEMA) de SIGH_GR3.
    /// </summary>
    [Table("SESIS_SISTEM")]
    public class Sistema
    {
        [Key]
        [Column("SESIS_CODIGO")]
        [StringLength(2)]
        public string CodigoSistema { get; set; }

        [Required]
        [Column("SESIS_NOMBRE")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Column("SESIS_ACTIVO")]
        public bool? Activo { get; set; }
    }
}
