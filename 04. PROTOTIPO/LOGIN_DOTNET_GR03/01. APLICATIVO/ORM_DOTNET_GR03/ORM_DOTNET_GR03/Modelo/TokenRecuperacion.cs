using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SETOK_RECUPE, agregada para los enlaces de recuperacion de clave.
    /// </summary>
    [Table("SETOK_RECUPE")]
    public class TokenRecuperacion
    {
        [Key]
        [Column("SETOK_CODIGO")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Codigo { get; set; }

        [Required]
        [Column("SETOK_TOKEN")]
        [StringLength(64)]
        public string Token { get; set; }

        [Column("SETOK_FECCRE")]
        public DateTime FechaCreacion { get; set; }

        [Column("SETOK_EXPIRA")]
        public DateTime Expira { get; set; }

        [Column("SETOK_USADO")]
        public bool Usado { get; set; }

        [Required]
        [Column("SEUSU_CODIGO")]
        [StringLength(6)]
        public string CodigoUsuario { get; set; }

        [ForeignKey("CodigoUsuario")]
        public Usuario Usuario { get; set; }
    }
}
