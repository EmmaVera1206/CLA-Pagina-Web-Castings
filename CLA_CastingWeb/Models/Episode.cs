using System.ComponentModel.DataAnnotations;

namespace CLA_CastingWeb.Models
{
    public class Episode
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El título del capítulo es obligatorio.")]
        [StringLength(150)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Descripcion { get; set; }

        [StringLength(50)]
        public string? NumeroCapitulo { get; set; }

        [StringLength(500)]
        public string? ImagenUrl { get; set; }

        [StringLength(500)]
        public string? VideoUrl { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaPublicacion { get; set; }

        public bool Publicado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}