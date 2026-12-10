namespace GlamBook.Tests
{
    public class ServicioTests
    {
        [Fact(DisplayName = "CP-14 HU-09 Maquillaje cobra el precio base")]
        public void PrecioBase() => Assert.Equal(2000m, Datos.Social().Calcular());

        [Fact(DisplayName = "CP-15 HU-09 La prueba de novia suma 30 por ciento")]
        public void PrecioConPrueba() => Assert.Equal(11050m, Datos.Novia().Calcular());

        [Theory(DisplayName = "CP-16 HU-10 Aplica descuentos validos")]
        [InlineData(0, 11050)]
        [InlineData(10, 9945)]
        [InlineData(100, 0)]
        public void Descuento(int porcentaje, int esperado) =>
            Assert.Equal(esperado, Datos.Novia().Calcular(porcentaje));

        [Theory(DisplayName = "CP-17 HU-10 Rechaza descuentos fuera de rango")]
        [InlineData(-1)]
        [InlineData(101)]
        public void DescuentoInvalido(int porcentaje) =>
            Assert.Throws<ArgumentException>(() => Datos.Novia().Calcular(porcentaje));
    }
}
