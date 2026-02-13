using System;
using System.Collections.Generic;
using System.Text;
using FluentValidation.Results;

namespace Dientes.Limpios.Aplicacion.Excepciones
{
    public class ExcepcionDeValidacion: Exception
    {
        public List<string> ErroresDeValidacion { get; set; } = [];

        public ExcepcionDeValidacion(ValidationResult validationResult)
        {
            foreach(var errorDeValidacion in validationResult.Errors)
            {
                ErroresDeValidacion.Add(errorDeValidacion.ErrorMessage);
            }
        }
    }
}
