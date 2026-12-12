using Excursiones.Domain.Entities;
using Excursiones.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Excursiones.Infrastructure.Persistence.Seed;

public static class DatosInicialesSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Guia>().HasData(
            new
            {
                Id = 1,
                FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Activo = true,
                NombreCompleto = "Capitán Carlos Méndez",
                Documento = "001-1122334-5",
                Telefono = "809-555-0101",
                Email = "carlos.guia@coralbay.do",
                Certificacion = "Patrón de Yate & Rescate Acuático",
                Especialidad = "Catamarán y Arrecifes",
                Idiomas = "Español / Inglés / Francés",
                Disponible = true
            },
            new
            {
                Id = 2,
                FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Activo = true,
                NombreCompleto = "Mariana Guzmán",
                Documento = "001-7788990-2",
                Telefono = "829-555-0202",
                Email = "mariana.guia@coralbay.do",
                Certificacion = "Instructora PADI Master Scuba",
                Especialidad = "Buceo y Avistamiento Marino",
                Idiomas = "Español / Inglés",
                Disponible = true
            }
        );

        modelBuilder.Entity<Cliente>().HasData(
            new
            {
                Id = 1,
                FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Activo = true,
                NombreCompleto = "Valeria Rosario",
                Documento = "402-9988776-1",
                Telefono = "829-555-0199",
                Email = "valeria.rosario@correo.do",
                Nacionalidad = "República Dominicana"
            },
            new
            {
                Id = 2,
                FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Activo = true,
                NombreCompleto = "Sebastián Almonte",
                Documento = "001-4455667-8",
                Telefono = "809-555-0344",
                Email = "sebastian.almonte@correo.do",
                Nacionalidad = "República Dominicana"
            }
        );

        modelBuilder.Entity<Excursion>().HasData(
            new
            {
                Id = 1,
                FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Activo = true,
                Titulo = "Isla Saona & Piscina Natural VIP",
                Ubicacion = "Bayahíbe • Parque Nacional del Este",
                PuntoEncuentro = "Muelle Turístico Bayahíbe - Pier 3",
                Categoria = CategoriaExcursion.Catamaran,
                FechaSalida = new DateTime(2026, 12, 20, 8, 30, 0, DateTimeKind.Utc),
                DuracionHoras = 7,
                PrecioPorPersona = 65.00m,
                CupoMaximo = 24,
                CupoDisponible = 24,
                GuiaId = 1
            },
            new
            {
                Id = 2,
                FechaCreacion = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc),
                Activo = true,
                Titulo = "Expedición Arrecife Isla Catalina",
                Ubicacion = "La Romana • Mar Caribe",
                PuntoEncuentro = "Marina Casa de Campo - Dock B",
                Categoria = CategoriaExcursion.Snorkel,
                FechaSalida = new DateTime(2026, 12, 22, 9, 0, 0, DateTimeKind.Utc),
                DuracionHoras = 5,
                PrecioPorPersona = 85.00m,
                CupoMaximo = 16,
                CupoDisponible = 16,
                GuiaId = 2
            }
        );
    }
}
