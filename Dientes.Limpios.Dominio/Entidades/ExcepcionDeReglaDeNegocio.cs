using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Dominio.Entidades
{
    public class ExcepcionDeReglaDeNegocio : Exception
    {
        public ExcepcionDeReglaDeNegocio(string mensaje) : base(mensaje)
        {
            
        }
    }
}
