using CLA_CastingWeb.Enums;
using System.ComponentModel.DataAnnotations;

namespace CLA_CastingWeb.ViewModels
{
    public class ReviewApplicationViewModel
    {
        public int ApplicationId { get; set; }

        [Required]
        public ApplicationStatus Estado { get; set; }

        [StringLength(1000)]
        public string? MensajeAdministrador { get; set; }
    }
}