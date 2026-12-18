using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SEOPC_OPCION (OPCION): funcionalidades del menu, por ejemplo DEP.
    /// </summary>
    [Table("SEOPC_OPCION")]
    public class Opcion
    {
        [Key]
        [Column("SEOPC_CODIGO")]
        [StringLength(3)]
        public string CodigoOpcion { get; set; }

        [Required]
        [Column("SEOPC_NOMBRE")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required]
        [Column("SEOPC_MODULO")]
        [StringLength(255)]
        public string Modulo { get; set; }

        [Required]
        [Column("SEOPC_OPERAC")]
        [StringLength(255)]
        public string Operacion { get; set; }

        [Column("SEOPC_DESCRI")]
        public string Descripcion { get; set; }

        [Required]
        [Column("SEOPC_ACTIVO")]
        public bool? Activo { get; set; }

        [Required]
        [Column("SESIS_CODIGO")]
        [StringLength(2)]
        public string CodigoSistema { get; set; }

        [ForeignKey("CodigoSistema")]
        public Sistema Sistema { get; set; }

        [Required]
        [Column("SEEST_CODIGO")]
        [StringLength(1)]
        public string CodigoEstado { get; set; }

        [ForeignKey("CodigoEstado")]
        public Estado Estado { get; set; }
    }
}
