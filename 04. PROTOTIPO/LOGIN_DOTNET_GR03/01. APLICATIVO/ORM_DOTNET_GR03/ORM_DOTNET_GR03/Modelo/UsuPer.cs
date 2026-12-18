using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SEUXP_USUPER: asignacion de un perfil a un usuario con fechas de vigencia.
    /// </summary>
    [Table("SEUXP_USUPER")]
    public class UsuPer
    {
        [Key]
        [Column("SEUXP_CODIGO")]
        [StringLength(6)]
        public string CodigoAsignacion { get; set; }

        [Column("SEUXP_DESDE")]
        public DateTime Desde { get; set; }

        [Column("SEUXP_HASTA")]
        public DateTime? Hasta { get; set; }

        [Required]
        [Column("SEUXP_AMBITO")]
        [StringLength(255)]
        public string Ambito { get; set; }

        [Required]
        [Column("SEUXP_VIGENT")]
        public bool? Vigente { get; set; }

        [Required]
        [Column("SEUSU_CODIGO")]
        [StringLength(6)]
        public string CodigoUsuario { get; set; }

        [ForeignKey("CodigoUsuario")]
        public Usuario Usuario { get; set; }

        [Required]
        [Column("SEPER_CODIGO")]
        [StringLength(3)]
        public string CodigoPerfil { get; set; }

        [ForeignKey("CodigoPerfil")]
        public Perfil Perfil { get; set; }

        /// <summary>Usuario que realizo la asignacion (SEUSU_CODIGO_ASIGNA).</summary>
        [Required]
        [Column("SEUSU_CODIGO_ASIGNA")]
        [StringLength(6)]
        public string CodigoAsignadoPor { get; set; }

        [ForeignKey("CodigoAsignadoPor")]
        public Usuario AsignadoPor { get; set; }
    }
}
