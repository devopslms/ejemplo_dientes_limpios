using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Aplicacion.Excepciones
{
    public class ExcepcionDeMediador: Exception
    {
        public ExcepcionDeMediador(string mensaje)
            : base(mensaje)
        {
            
        }
    }
}
