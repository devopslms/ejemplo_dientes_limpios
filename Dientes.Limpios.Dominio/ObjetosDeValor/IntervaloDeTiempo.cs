using Dientes.Limpios.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Dominio.ObjetosDeValor
{
    public record IntervaloDeTiempo
    {
        public DateTime Inicio { get; }
        public DateTime Fin { get; }

        public IntervaloDeTiempo(DateTime inicio, DateTime fin)
        {
            if (inicio > fin)
            {
                throw new ExcepcionDeReglaDeNegocio($"La fecha de einicio no puede ser posterior a la fecha fin");
            }

            Inicio = inicio;
            Fin = fin;
        }
    }
}
