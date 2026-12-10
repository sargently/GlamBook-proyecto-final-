using GlamBook.Entities;

namespace GlamBook.Tests
{
    // Datos de prueba compartidos
    internal static class Datos
    {
        public static readonly DateTime Base = new(2027, 1, 15, 10, 0, 0);

        public static Clienta Clienta(int id = 1) =>
            new(id, "Ana", "Pérez", "809-000-0000", "ana@correo.com", new DateTime(2026, 1, 1));

        public static ServicioMaquillaje Social() =>
            new("Maquillaje Social", "Eventos", 2000m, 60, "Natural");

        public static ServicioNovias Novia(bool prueba = true) =>
            new("Paquete Novia", "Boda", 8500m, 180, "Premium", prueba);
    }
}
