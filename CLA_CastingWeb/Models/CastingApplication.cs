using CLA_CastingWeb.Enums;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CLA_CastingWeb.Models
{
    public class CastingApplication
    {
        public int Id { get; set; }

        [Required]
        public int CastingCallId { get; set; }

        [ForeignKey("CastingCallId")]
        public CastingCall? CastingCall { get; set; }

        [Required]
        public int ActorProfileId { get; set; }

        [ForeignKey("ActorProfileId")]
        public ActorProfile? ActorProfile { get; set; }

        public ApplicationStatus Estado { get; set; } = ApplicationStatus.Pendiente;

        [StringLength(1000)]
        public string? MensajeAdministrador { get; set; }

        public DateTime FechaPostulacion { get; set; } = DateTime.Now;

        public DateTime? FechaRevision { get; set; }

        public string? RevisadoPorAdminId { get; set; }

        [ForeignKey("RevisadoPorAdminId")]
        public IdentityUser? RevisadoPorAdmin { get; set; }
    }
}
