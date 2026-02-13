using Dientes.Limpios.Aplicacion.Contratos.Repositorios;
using Dientes.Limpios.Aplicacion.Excepciones;
using Dientes.Limpios.Aplicacion.Utilidades.Mediador;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Aplicacion.CasosDeUso.Consultorios.Consultas.ObtenerDetalleConsultorio
{
    public class CasoDeUsoObtenerDetalleConsultorio : IRequestHandler<ConsultaObtenerDetalleConsultorio, ConsultorioDetalleDTO>
    {
        private readonly IRepositorioConsultorios repositorio;

        public CasoDeUsoObtenerDetalleConsultorio(IRepositorioConsultorios repositorio)
        {
            this.repositorio = repositorio;
        }
        public async Task<ConsultorioDetalleDTO> Handle(ConsultaObtenerDetalleConsultorio request)
        {
            var consultorio = await repositorio.ObtenerPorId(request.Id);

            if(consultorio is not null)
            {
                throw new ExcepcionNoEncontrado();
            }

            return consultorio.ADto();
        }
    }
}
