using Dientes.Limpios.Dominio.Entidades;
using Dientes.Limpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Pruebas.Dominio.ObjetosDeValor
{
    [TestClass]
    public class EmailTests
    {
        [TestMethod]
        public void Constructor_EmailNulo_LanzaExcepcion()
        {
            //new Email(null!);
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Email(null!));
        }

        [TestMethod]
        public void Constructor_EmailSinArroba_LanzaExcepcion()
        {
            //new Email(null!);
            Assert.ThrowsExactly<ExcepcionDeReglaDeNegocio>(() => new Email("sigbxm.com"));
        }

        [TestMethod]
        public void Constructor_EmailValido_NoLanzaExcepcion()
        {
            //new Email(null!);
            new Email("sigbxm@hotmail.com");
        }
    }
}
