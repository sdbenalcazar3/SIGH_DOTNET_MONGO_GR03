using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ORM_DOTNET_GR03.Modelo
{
    /// <summary>
    /// Entidad de la tabla PEPER_PERSON (PERSONA). Cada persona pertenece a un departamento (PEDEP_CODIGO)
    /// y tiene un cargo (PECAR_CODIGO).
    /// </summary>
    [Table("PEPER_PERSON")]
    public class Persona
    {
        [Key]
        [Column("PEPER_CODIGO")]
        [StringLength(6)]
        public string CodigoPersona { get; set; }

        [Required]
        [Column("PEPER_CODEXT")]
        [StringLength(10)]
        public string CodigoExterno { get; set; }

        [Required]
        [Column("PEPER_NOMBRE")]
        [StringLength(255)]
        public string Nombres { get; set; }

        [Required]
        [Column("PEPER_APELLI")]
        [StringLength(150)]
        public string Apellidos { get; set; }

        [Required]
        [Column("PEPER_FUNCIO")]
        [StringLength(255)]
        public string Funcion { get; set; }

        [Column("PEPER_HABILI")]
        [StringLength(255)]
        public string Habilitacion { get; set; }

        [Required]
        [Column("PEPER_ACTIVO")]
        public bool? Activo { get; set; }

        [Column("PEPER_TIPDOC")]
        [StringLength(30)]
        public string TipoDocumento { get; set; }

        [Column("PEPER_NUMDOC")]
        [StringLength(30)]
        public string NumeroDocumento { get; set; }

        [Column("PEPER_FECNAC")]
        public DateTime? FechaNacimiento { get; set; }

        [Column("PEPER_TELEFO")]
        [StringLength(30)]
        public string Telefono { get; set; }

        [Column("PEPER_CORREO")]
        [StringLength(150)]
        public string Correo { get; set; }

        [Column("PEGEN_CODIGO")]
        [StringLength(1)]
        public string CodigoGenero { get; set; }

        [ForeignKey("CodigoGenero")]
        public Genero Genero { get; set; }

        [Column("PEEST_CODIGO")]
        [StringLength(1)]
        public string CodigoEstadoCivil { get; set; }

        [ForeignKey("CodigoEstadoCivil")]
        public EstadoCivil EstadoCivil { get; set; }

        [Required]
        [Column("PEDEP_CODIGO")]
        [StringLength(3)]
        public string CodigoDepartamento { get; set; }

        [ForeignKey("CodigoDepartamento")]
        public Departamento Departamento { get; set; }

        [Required]
        [Column("PECAR_CODIGO")]
        [StringLength(3)]
        public string CodigoCargo { get; set; }

        [ForeignKey("CodigoCargo")]
        public Cargo Cargo { get; set; }
    }
}
