using Dientes.Limpios.Dominio.Entidades;
using Dientes.Limpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Pruebas.Dominio.Entidades
{
    [TestClass]
    public class DentistaTests
    {
        [TestMethod]
        public void Constructor_NombreNulo_LanzaExcepcion()
        {
            var email = new Email("sigonzalez@lms.com");
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Dentista(null!, email));
        }

        [TestMethod]
        public void Constructor_EmailNulo_LanzaExcepcion()
        {
            Email email = null!; //new Email("sigonzalez@lms.com");
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Dentista("Iván", email));
        }
    }
}
