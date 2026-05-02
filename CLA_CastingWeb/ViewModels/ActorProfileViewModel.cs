using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace CLA_CastingWeb.ViewModels
{
    public class ActorProfileViewModel
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(150)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "La edad es obligatoria.")]
        [Range(1, 120, ErrorMessage = "Ingresa una edad válida.")]
        public int Edad { get; set; }

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
        [DataType(DataType.Date)]
        public DateTime FechaNacimiento { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(20)]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingresa un correo válido.")]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La ciudad es obligatoria.")]
        [StringLength(100)]
        public string Ciudad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El estado es obligatorio.")]
        [StringLength(100)]
        public string Estado { get; set; } = string.Empty;

        [StringLength(20)]
        public string? Estatura { get; set; }

        [StringLength(80)]
        public string? Complexion { get; set; }

        [StringLength(50)]
        public string? ColorOjos { get; set; }

        [StringLength(50)]
        public string? ColorCabello { get; set; }

        public bool TieneExperiencia { get; set; }

        [StringLength(1000)]
        public string? DescripcionExperiencia { get; set; }

        [StringLength(1000)]
        public string? Habilidades { get; set; }

        [StringLength(500)]
        public string? RedesSociales { get; set; }

        [StringLength(500)]
        public string? DisponibilidadHorario { get; set; }

        public bool SabeConducirAuto { get; set; }

        public bool SabeConducirMoto { get; set; }

        public bool SabeAndarBici { get; set; }

        public bool SabeUsarPatines { get; set; }

        public bool AceptaEscenasBeso { get; set; }

        [StringLength(500)]
        public string? FotoRostroUrl { get; set; }

        [StringLength(500)]
        public string? FotoCuerpoUrl { get; set; }

        [StringLength(500)]
        public string? VideoPresentacionUrl { get; set; }

        [StringLength(500)]
        public string? CvArtisticoUrl { get; set; }

        public bool AirtableCompletado { get; set; }

        public IFormFile? FotoRostroFile { get; set; }

        public IFormFile? FotoCuerpoFile { get; set; }

        public IFormFile? CvArtisticoFile { get; set; }
    }
}