using CLA_CastingWeb.Enums;
using CLA_CastingWeb.Models;

namespace CLA_CastingWeb.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(ApplicationDbContext context)
        {
            if (!context.CastingCalls.Any())
            {
                var castings = new List<CastingCall>
                {
                    new CastingCall
                    {
                        Titulo = "Casting para escena dramática familiar",
                        Descripcion = "Se buscan talentos con capacidad para interpretar una escena emocional relacionada con conflictos familiares y reconciliación.",
                        Capitulo = "Capítulo especial familiar",
                        FechaGrabacion = DateTime.Now.AddDays(15),
                        LugarGrabacion = "Monterrey, Nuevo León",
                        Requisitos = "Disponibilidad para grabar en Monterrey. Facilidad para expresar emociones frente a cámara.",
                        PerfilBuscado = "Hombres y mujeres de 25 a 45 años con o sin experiencia actoral.",
                        EdadMinima = 25,
                        EdadMaxima = 45,
                        GeneroBuscado = "Indistinto",
                        FechaLimitePostulacion = DateTime.Now.AddDays(7),
                        EstadoCasting = CastingStatus.Abierto,
                        Publicado = true,
                        FechaCreacion = DateTime.Now
                    },
                    new CastingCall
                    {
                        Titulo = "Casting para personaje joven en conflicto social",
                        Descripcion = "Convocatoria para interpretar a un personaje joven que atraviesa una situación emocional intensa relacionada con presión social y decisiones familiares.",
                        Capitulo = "Capítulo juvenil",
                        FechaGrabacion = DateTime.Now.AddDays(20),
                        LugarGrabacion = "Monterrey, Nuevo León",
                        Requisitos = "Buena expresión corporal, disponibilidad de horario y compromiso con producción.",
                        PerfilBuscado = "Jóvenes de 18 a 28 años con habilidad para improvisación.",
                        EdadMinima = 18,
                        EdadMaxima = 28,
                        GeneroBuscado = "Indistinto",
                        FechaLimitePostulacion = DateTime.Now.AddDays(10),
                        EstadoCasting = CastingStatus.Abierto,
                        Publicado = true,
                        FechaCreacion = DateTime.Now
                    },
                    new CastingCall
                    {
                        Titulo = "Casting para escena de pareja",
                        Descripcion = "Se buscan perfiles con facilidad para interpretar emociones intensas en una escena de pareja con alto peso dramático.",
                        Capitulo = "Capítulo relación y pérdida",
                        FechaGrabacion = DateTime.Now.AddDays(25),
                        LugarGrabacion = "Monterrey, Nuevo León",
                        Requisitos = "Disponibilidad para audición previa. Disposición para escena emocional de pareja.",
                        PerfilBuscado = "Actores o participantes de 22 a 38 años.",
                        EdadMinima = 22,
                        EdadMaxima = 38,
                        GeneroBuscado = "Indistinto",
                        FechaLimitePostulacion = DateTime.Now.AddDays(12),
                        EstadoCasting = CastingStatus.Abierto,
                        Publicado = true,
                        FechaCreacion = DateTime.Now
                    }
                };

                context.CastingCalls.AddRange(castings);
            }

            if (!context.Episodes.Any())
            {
                var episodes = new List<Episode>
                {
                    new Episode
                    {
                        Titulo = "Historia de una familia rota",
                        Descripcion = "Una historia dramática sobre reconciliación, culpa y segundas oportunidades.",
                        NumeroCapitulo = "01",
                        FechaPublicacion = DateTime.Now.AddDays(-20),
                        Publicado = true,
                        FechaCreacion = DateTime.Now
                    },
                    new Episode
                    {
                        Titulo = "Decisiones que cambian vidas",
                        Descripcion = "Un capítulo centrado en los conflictos emocionales que surgen de una decisión difícil.",
                        NumeroCapitulo = "02",
                        FechaPublicacion = DateTime.Now.AddDays(-12),
                        Publicado = true,
                        FechaCreacion = DateTime.Now
                    },
                    new Episode
                    {
                        Titulo = "Cuando el perdón llega tarde",
                        Descripcion = "Una historia humana sobre pérdida, arrepentimiento y perdón.",
                        NumeroCapitulo = "03",
                        FechaPublicacion = DateTime.Now.AddDays(-5),
                        Publicado = true,
                        FechaCreacion = DateTime.Now
                    }
                };

                context.Episodes.AddRange(episodes);
            }

            await context.SaveChangesAsync();
        }
    }
}
