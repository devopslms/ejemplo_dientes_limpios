using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Dominio.Entidades
{
    public class Consultorio
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; }

        public Consultorio(string nombre)
        {
            if(string.IsNullOrWhiteSpace(nombre))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(nombre)} es obligatorio");
            }

            Id = Guid.CreateVersion7();
            Nombre = nombre;
        }

    }
}
