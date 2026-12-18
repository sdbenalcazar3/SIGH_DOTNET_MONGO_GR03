using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SEOXP_OPCPER: permiso que concede una opcion a un perfil.
    /// </summary>
    [Table("SEOXP_OPCPER")]
    public class OpcPer
    {
        [Key]
        [Column("SEOXP_CODIGO")]
        [StringLength(6)]
        public string CodigoPermiso { get; set; }

        [Required]
        [Column("SEOXP_AMBITO")]
        [StringLength(255)]
        public string Ambito { get; set; }

        [Required]
        [Column("SEOXP_VIGENT")]
        public bool? Vigente { get; set; }

        [Column("SEOXP_DESDE")]
        public DateTime Desde { get; set; }

        [Column("SEOXP_HASTA")]
        public DateTime? Hasta { get; set; }

        [Required]
        [Column("SEPER_CODIGO")]
        [StringLength(3)]
        public string CodigoPerfil { get; set; }

        [ForeignKey("CodigoPerfil")]
        public Perfil Perfil { get; set; }

        [Required]
        [Column("SEOPC_CODIGO")]
        [StringLength(3)]
        public string CodigoOpcion { get; set; }

        [ForeignKey("CodigoOpcion")]
        public Opcion Opcion { get; set; }

        /// <summary>Usuario que concedio el permiso (SEUSU_CODIGO).</summary>
        [Required]
        [Column("SEUSU_CODIGO")]
        [StringLength(6)]
        public string CodigoConcedidoPor { get; set; }

        [ForeignKey("CodigoConcedidoPor")]
        public Usuario ConcedidoPor { get; set; }
    }
}
