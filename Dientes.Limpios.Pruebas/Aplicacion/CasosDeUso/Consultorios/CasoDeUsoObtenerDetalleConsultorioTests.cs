using Dientes.Limpios.Aplicacion.CasosDeUso.Consultorios.Consultas.ObtenerDetalleConsultorio;
using Dientes.Limpios.Aplicacion.Contratos.Repositorios;
using Dientes.Limpios.Dominio.Entidades;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Pruebas.Aplicacion.CasosDeUso.Consultorios
{
    [TestClass]
    public class CasoDeUsoObtenerDetalleConsultorioTests
    {
        private IRepositorioConsultorios repositorio;
        private CasoDeUsoObtenerDetalleConsultorio casoDeUso;

        [TestInitialize]
        public void Setup()
        {
            repositorio = Substitute.For<IRepositorioConsultorios>();
            casoDeUso = new CasoDeUsoObtenerDetalleConsultorio(repositorio);
        }

        [TestMethod]
        public async Task Handle_ConsultorioExisteRetornaDTO()
        {
            // Preparación
            var consultorio = new Consultorio("Consultorio A");
            var id = consultorio.Id;
            var consulta = new ConsultaObtenerDetalleConsultorio { Id = id};
            repositorio.ObtenerPorId(id).Returns(consultorio);

            //Prueba
            var resultado = await casoDeUso.Handle(consulta);

            //Verificación
            Assert.IsNotNull(resultado);
            Assert.AreEqual(id, resultado.Id);
            Assert.AreEqual("Consultorio A", resultado.Nombre);
        }
    }
}
