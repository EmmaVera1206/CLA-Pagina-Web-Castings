using CLA_CastingWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CLA_CastingWeb.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ActorProfile> ActorProfiles { get; set; }
        public DbSet<CastingCall> CastingCalls { get; set; }
        public DbSet<CastingApplication> CastingApplications { get; set; }
        public DbSet<Episode> Episodes { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ActorProfile>()
                .HasOne(a => a.User)
                .WithOne()
                .HasForeignKey<ActorProfile>(a => a.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<CastingApplication>()
                .HasOne(ca => ca.CastingCall)
                .WithMany(c => c.CastingApplications)
                .HasForeignKey(ca => ca.CastingCallId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CastingApplication>()
                .HasOne(ca => ca.ActorProfile)
                .WithMany(a => a.CastingApplications)
                .HasForeignKey(ca => ca.ActorProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<CastingApplication>()
                .HasOne(ca => ca.RevisadoPorAdmin)
                .WithMany()
                .HasForeignKey(ca => ca.RevisadoPorAdminId)
                .OnDelete(DeleteBehavior.SetNull);

            builder.Entity<CastingApplication>()
                .HasIndex(ca => new { ca.CastingCallId, ca.ActorProfileId })
                .IsUnique();
        }
    }
}