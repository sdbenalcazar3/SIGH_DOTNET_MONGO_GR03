using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla SEPER_PERFIL (PERFIL). Los permisos del perfil estan en SEOXP_OPCPER.
    /// </summary>
    [Table("SEPER_PERFIL")]
    public class Perfil
    {
        public Perfil()
        {
            Permisos = new List<OpcPer>();
        }

        [Key]
        [Column("SEPER_CODIGO")]
        [StringLength(3)]
        public string CodigoPerfil { get; set; }

        [Required]
        [Column("SEPER_NOMBRE")]
        [StringLength(255)]
        public string Nombre { get; set; }

        [Required]
        [Column("SEPER_ACTIVO")]
        public bool? Activo { get; set; }

        [Column("SEPER_DESCRI")]
        public string Descripcion { get; set; }

        [Column("SEPER_OBSERV")]
        public string Observacion { get; set; }

        [Required]
        [Column("SEEST_CODIGO")]
        [StringLength(1)]
        public string CodigoEstado { get; set; }

        [ForeignKey("CodigoEstado")]
        public Estado Estado { get; set; }

        [InverseProperty("Perfil")]
        public List<OpcPer> Permisos { get; set; }
    }
}
