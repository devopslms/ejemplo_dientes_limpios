using Dientes.Limpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace Dientes.Limpios.Dominio.Entidades
{
    public class Dentista
    {
        public Guid Id { get; private set; }
        public string Nombre { get; private set; } = null!;
        public Email Email { get; private set; } = null!;

        public Dentista(string nombre, Email email)
        {
            if (string.IsNullOrWhiteSpace(nombre))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(nombre)} es obligatorio");
            }

            if (email is null)
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(email)} es obligatorio");
            }

            //if (string.IsNullOrWhiteSpace(email))
            //{
            //    throw new ExcepcionDeReglaDeNegocio($"El {nameof(email)} es obligatorio");
            //}

            //if (!email.Contains("@"))
            //{
            //    throw new ExcepcionDeReglaDeNegocio($"El {nameof(email)} no es válido");
            //}


            Id = Guid.CreateVersion7();
            Nombre = nombre;
            Email = email;
        }
    }
}
