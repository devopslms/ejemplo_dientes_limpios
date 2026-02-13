using Dientes.Limpios.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Dientes.Limpios.Dominio.ObjetosDeValor
{
    public record Email
    {
        public string Valor { get; } = null!;
        public Email(string email) 
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(email)} es obligatorio");
            }

            if (!email.Contains("@"))
            {
                throw new ExcepcionDeReglaDeNegocio($"El {nameof(email)} no es válido");
            }
            Valor = email;
        }
    }
}
