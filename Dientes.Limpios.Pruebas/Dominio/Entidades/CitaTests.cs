using Dientes.Limpios.Dominio.Entidades;
using Dientes.Limpios.Dominio.Enums;
using Dientes.Limpios.Dominio.ObjetosDeValor;
using Microsoft.Testing.Platform.Extensions.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class CitaTests
    {
        private Guid _pacienteId = Guid.NewGuid();
        private Guid _dentistaId = Guid.NewGuid();
        private Guid _consultorioId = Guid.NewGuid();
        private IntervaloDeTiempo _intervalo = new IntervaloDeTiempo(DateTime.UtcNow.AddDays(1), DateTime.UtcNow.AddDays(2));

        [TestMethod]
        public void Constructor_CitaValida_EstadoEsProgramada()
        {
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervalo);

            Assert.AreEqual(_pacienteId, cita.PacienteId);
            Assert.AreEqual(_dentistaId, cita.DentistaId);
            Assert.AreEqual(_consultorioId, cita.ConsultorioId);
            Assert.AreEqual(EstadoCita.Programada, cita.Estado);
            Assert.AreNotEqual(Guid.Empty, cita.Id);

            //Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Dentista(null!, email));
        }

        [TestMethod]
        public void Constructor_FechaInicio_LanzaExcepcion()
        {
            var intervalo =  new IntervaloDeTiempo(DateTime.UtcNow.AddDays(-1), DateTime.UtcNow);
            //var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, intervalo);
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Cita(_pacienteId, _dentistaId, _consultorioId, intervalo));
        }

        [TestMethod]
        public void Cancelar_CitaProgramada_CambiaEstadoACancelada()
        {
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervalo);
            cita.Cancelar();
            Assert.AreEqual(EstadoCita.Cancelada, cita.Estado);
        }

        [TestMethod]
        public void Cancelar_CitaNoProgramada_LanzaExcepcion()
        {
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervalo);
            cita.Cancelar();
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => cita.Cancelar());
        }

        [TestMethod]
        public void Completar_CitaProgramada_CambiaEstadoACancelada()
        {
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervalo);
            cita.Completar();
            Assert.AreEqual(EstadoCita.Completada, cita.Estado);
        }

        [TestMethod]
        public void Completar_CitaCancelada_LanzaExcepcion()
        {
            var cita = new Cita(_pacienteId, _dentistaId, _consultorioId, _intervalo);
            cita.Cancelar();
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => cita.Completar());
        }
    }
}
