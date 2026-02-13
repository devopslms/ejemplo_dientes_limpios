using Dientes.Limpios.Dominio.Entidades;
using Dientes.Limpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class ConsultorioTests
    {
        [TestMethod]
        public void Constructur_NombreNulo_LanzaExcepcion()
        {
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Consultorio(null!));
        }
    }
}
