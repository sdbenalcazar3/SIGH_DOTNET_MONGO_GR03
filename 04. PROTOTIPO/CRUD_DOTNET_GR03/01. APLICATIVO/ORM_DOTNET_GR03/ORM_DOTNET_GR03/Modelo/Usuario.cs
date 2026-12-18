using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SEUSU_USUARI (USUARIO). Contiene los datos que usa el login:
    /// hash de la clave, intentos fallidos, bloqueo y estado.
    /// En C# una propiedad no puede llamarse igual que su clase, por eso SEUSU_USUARI se mapea a NombreUsuario.
    /// </summary>
    [Table("SEUSU_USUARI")]
    public class Usuario
    {
        public Usuario()
        {
            Asignaciones = new List<UsuPer>();
        }

        [Key]
        [Column("SEUSU_CODIGO")]
        [StringLength(6)]
        public string CodigoUsuario { get; set; }

        [Required]
        [Column("SEUSU_USUARI")]
        [StringLength(255)]
        public string NombreUsuario { get; set; }

        [Required]
        [Column("SEUSU_HASHCL")]
        [StringLength(255)]
        public string HashClave { get; set; }

        [Column("SEUSU_INTFAL")]
        public int IntentosFallidos { get; set; }

        [Column("SEUSU_BLOHAS")]
        public DateTime? BloqueoHasta { get; set; }

        [Column("SEUSU_FECCRE")]
        public DateTime FechaCreacion { get; set; }

        [Column("SEUSU_FECMOD")]
        public DateTime? FechaModificacion { get; set; }

        [Column("SEUSU_PIEFIR")]
        [StringLength(200)]
        public string PieFirma { get; set; }

        [Required]
        [Column("PEPER_CODIGO")]
        [StringLength(6)]
        public string CodigoPersona { get; set; }

        [ForeignKey("CodigoPersona")]
        public Persona Persona { get; set; }

        [Required]
        [Column("SEEST_CODIGO")]
        [StringLength(1)]
        public string CodigoEstado { get; set; }

        [ForeignKey("CodigoEstado")]
        public Estado Estado { get; set; }

        /// <summary>Perfiles asignados al usuario (SEUXP_USUPER.SEUSU_CODIGO).</summary>
        [InverseProperty("Usuario")]
        public List<UsuPer> Asignaciones { get; set; }
    }
}
