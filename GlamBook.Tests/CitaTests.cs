using GlamBook.BLL;
using GlamBook.Entities;

namespace GlamBook.Tests
{
    public class CitaTests
    {
        private readonly CitaBLL _bll = new();

        private Cita Agendar(DateTime fecha) =>
            _bll.AgendarCita(Datos.Clienta(), Datos.Social(), fecha);

        [Fact(DisplayName = "CP-03 HU-04 Agenda una cita en estado Pendiente")]
        public void AgendaCitaPendiente()
        {
            var cita = Agendar(Datos.Base);

            Assert.Equal(1, cita.CitaID);
            Assert.Equal(EstadoCita.Pendiente, cita.Estado);
        }

        [Theory(DisplayName = "CP-04 HU-05 Rechaza horarios que se cruzan")]
        [InlineData(0)]
        [InlineData(30)]
        [InlineData(-30)]
        public void RechazaCruce(int minutos)
        {
            Agendar(Datos.Base);

            Assert.Throws<InvalidOperationException>(() => Agendar(Datos.Base.AddMinutes(minutos)));
        }

        [Fact(DisplayName = "CP-05 HU-05 Permite citas consecutivas")]
        public void PermiteCitasConsecutivas()
        {
            Agendar(Datos.Base);
            Agendar(Datos.Base.AddMinutes(60));

            Assert.Equal(2, _bll.ObtenerTodas().Count);
        }

        [Fact(DisplayName = "CP-06 HU-05 Una cita cancelada libera el horario")]
        public void CanceladaLiberaHorario()
        {
            var cita = Agendar(Datos.Base);
            _bll.CancelarCita(cita.CitaID);

            var nueva = Agendar(Datos.Base);

            Assert.Equal(EstadoCita.Pendiente, nueva.Estado);
        }

        [Fact(DisplayName = "CP-07 HU-06 Cancela una cita")]
        public void CancelaCita()
        {
            var cita = Agendar(Datos.Base);
            _bll.CancelarCita(cita.CitaID);

            Assert.Equal(EstadoCita.Cancelada, cita.Estado);
        }

        [Fact(DisplayName = "CP-08 HU-06 No cancela una cita completada")]
        public void NoCancelaCompletada()
        {
            var cita = new Cita(1, Datos.Clienta(), Datos.Social(), Datos.Base,
                                EstadoCita.Completada, "");

            Assert.Throws<InvalidOperationException>(() => cita.Cancelar());
        }

        [Fact(DisplayName = "CP-09 HU-06 Informa si la cita no existe")]
        public void CitaInexistente()
        {
            Assert.Throws<KeyNotFoundException>(() => _bll.CancelarCita(99));
        }

        [Fact(DisplayName = "CP-10 HU-07 Reprograma a un horario libre")]
        public void Reprograma()
        {
            var cita = Agendar(Datos.Base);

            _bll.ReprogramarCita(cita.CitaID, Datos.Base.AddDays(1));

            Assert.Equal(Datos.Base.AddDays(1), cita.FechaHora);
        }

        [Fact(DisplayName = "CP-11 HU-07 Reprograma sobre su propio horario anterior")]
        public void ReprogramaSolapandoConsigoMisma()
        {
            var cita = Agendar(Datos.Base);

            _bll.ReprogramarCita(cita.CitaID, Datos.Base.AddMinutes(30));

            Assert.Equal(Datos.Base.AddMinutes(30), cita.FechaHora);
        }

        [Fact(DisplayName = "CP-12 HU-07 No reprograma una cita cancelada")]
        public void NoReprogramaCancelada()
        {
            var cita = Agendar(Datos.Base);
            _bll.CancelarCita(cita.CitaID);

            Assert.Throws<InvalidOperationException>(
                () => _bll.ReprogramarCita(cita.CitaID, Datos.Base.AddDays(1)));
        }

        [Fact(DisplayName = "CP-13 HU-08 El listado muestra clienta, servicio, estado y precio")]
        public void ResumenDeCita()
        {
            Agendar(Datos.Base);

            var texto = Assert.Single(_bll.ObtenerTodas()).ToString();

            Assert.Contains("Ana Pérez", texto);
            Assert.Contains("Maquillaje Social", texto);
            Assert.Contains("Pendiente", texto);
            Assert.Contains("RD$", texto);
        }
    }
}
