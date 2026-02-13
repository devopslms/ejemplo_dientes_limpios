using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Aplicacion.Contratos.Persistencia
{
    public interface IUnidadDeTrabajo
    {
        Task Persistir();
        Task Reversar();
    }
}
