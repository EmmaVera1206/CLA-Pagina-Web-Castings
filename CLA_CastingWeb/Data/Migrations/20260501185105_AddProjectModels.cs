using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CLA_CastingWeb.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddProjectModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ActorProfiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                    NombreCompleto = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Edad = table.Column<int>(type: "int", nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Ciudad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Estatura = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Complexion = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    ColorOjos = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ColorCabello = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TieneExperiencia = table.Column<bool>(type: "bit", nullable: false),
                    DescripcionExperiencia = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Habilidades = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    RedesSociales = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    DisponibilidadHorario = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SabeConducirAuto = table.Column<bool>(type: "bit", nullable: false),
                    SabeConducirMoto = table.Column<bool>(type: "bit", nullable: false),
                    SabeAndarBici = table.Column<bool>(type: "bit", nullable: false),
                    SabeUsarPatines = table.Column<bool>(type: "bit", nullable: false),
                    AceptaEscenasBeso = table.Column<bool>(type: "bit", nullable: false),
                    FotoRostroUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FotoCuerpoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VideoPresentacionUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    CvArtisticoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    AirtableCompletado = table.Column<bool>(type: "bit", nullable: false),
                    EstadoActor = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ActorProfiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ActorProfiles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "CastingCalls",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    Capitulo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FechaGrabacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LugarGrabacion = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: true),
                    Requisitos = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    PerfilBuscado = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: true),
                    EdadMinima = table.Column<int>(type: "int", nullable: true),
                    EdadMaxima = table.Column<int>(type: "int", nullable: true),
                    GeneroBuscado = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    FechaLimitePostulacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EstadoCasting = table.Column<int>(type: "int", nullable: false),
                    Publicado = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CastingCalls", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactMessages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Correo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Mensaje = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                    FechaEnvio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Leido = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactMessages", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Episodes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Titulo = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    NumeroCapitulo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ImagenUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    VideoUrl = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FechaPublicacion = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Publicado = table.Column<bool>(type: "bit", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Episodes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CastingApplications",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CastingCallId = table.Column<int>(type: "int", nullable: false),
                    ActorProfileId = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<int>(type: "int", nullable: false),
                    MensajeAdministrador = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    FechaPostulacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaRevision = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RevisadoPorAdminId = table.Column<string>(type: "nvarchar(450)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CastingApplications", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CastingApplications_ActorProfiles_ActorProfileId",
                        column: x => x.ActorProfileId,
                        principalTable: "ActorProfiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CastingApplications_AspNetUsers_RevisadoPorAdminId",
                        column: x => x.RevisadoPorAdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_CastingApplications_CastingCalls_CastingCallId",
                        column: x => x.CastingCallId,
                        principalTable: "CastingCalls",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ActorProfiles_UserId",
                table: "ActorProfiles",
                column: "UserId",
                unique: true,
                filter: "[UserId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_CastingApplications_ActorProfileId",
                table: "CastingApplications",
                column: "ActorProfileId");

            migrationBuilder.CreateIndex(
                name: "IX_CastingApplications_CastingCallId_ActorProfileId",
                table: "CastingApplications",
                columns: new[] { "CastingCallId", "ActorProfileId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CastingApplications_RevisadoPorAdminId",
                table: "CastingApplications",
                column: "RevisadoPorAdminId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CastingApplications");

            migrationBuilder.DropTable(
                name: "ContactMessages");

            migrationBuilder.DropTable(
                name: "Episodes");

            migrationBuilder.DropTable(
                name: "ActorProfiles");

            migrationBuilder.DropTable(
                name: "CastingCalls");
        }
    }
}
