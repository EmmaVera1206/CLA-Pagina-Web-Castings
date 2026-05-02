using CLA_CastingWeb.Enums;
using System.ComponentModel.DataAnnotations;

namespace CLA_CastingWeb.Models
{
    public class CastingCall
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del casting es obligatorio.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La descripción es obligatoria.")]
        [StringLength(2000)]
        public string Descripcion { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Capitulo { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaGrabacion { get; set; }

        [StringLength(150)]
        public string? LugarGrabacion { get; set; }

        [StringLength(1500)]
        public string? Requisitos { get; set; }

        [StringLength(1500)]
        public string? PerfilBuscado { get; set; }

        [Range(0, 120)]
        public int? EdadMinima { get; set; }

        [Range(0, 120)]
        public int? EdadMaxima { get; set; }

        [StringLength(80)]
        public string? GeneroBuscado { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaLimitePostulacion { get; set; }

        public CastingStatus EstadoCasting { get; set; } = CastingStatus.Abierto;

        public bool Publicado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public ICollection<CastingApplication> CastingApplications { get; set; } = new List<CastingApplication>();
    }
}