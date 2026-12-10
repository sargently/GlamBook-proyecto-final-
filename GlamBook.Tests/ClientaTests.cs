using GlamBook.Entities;

namespace GlamBook.Tests
{
    public class ClientaTests
    {
        [Fact(DisplayName = "CP-01 HU-01 Registra una clienta con datos validos")]
        public void CreaClientaValida()
        {
            var clienta = new Clienta("  Ana ", "Pérez", "809-000-0000", "ana@correo.com");

            Assert.Equal("Ana Pérez", clienta.NombreCompleto);
            Assert.Equal("ana@correo.com", clienta.Correo);
        }

        [Theory(DisplayName = "CP-02 HU-01 Rechaza campos obligatorios vacios")]
        [InlineData("", "Pérez", "809")]
        [InlineData("Ana", " ", "809")]
        [InlineData("Ana", "Pérez", "")]
        public void RechazaCamposVacios(string nombre, string apellido, string telefono)
        {
            Assert.Throws<ArgumentException>(
                () => new Clienta(nombre, apellido, telefono, "ana@correo.com"));
        }
    }
}
