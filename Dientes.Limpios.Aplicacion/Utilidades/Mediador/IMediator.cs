using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Dientes.Limpios.Aplicacion.Utilidades.Mediador
{
    public interface IMediator
    {
        Task<TResponse> Send<TResponse>(IRequest<TResponse> request);
    }
}
