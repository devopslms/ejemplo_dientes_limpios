using Dientes.Limpios.Aplicacion.Contratos.Persistencia;
using Dientes.Limpios.Aplicacion.Contratos.Repositorios;
using Dientes.Limpios.Aplicacion.Excepciones;
using Dientes.Limpios.Aplicacion.Utilidades.Mediador;
using Dientes.Limpios.Dominio.Entidades;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Aplicacion.CasosDeUso.Consultorios.Comandos.CrearConsultorio
{
    public class CasoDeUsoCrearConsultorio: IRequestHandler<ComandoCrearConsultorio, Guid>
    {
        private readonly IRepositorioConsultorios repositorio;
        private readonly IUnidadDeTrabajo unidadDeTrabajo;

        public CasoDeUsoCrearConsultorio(IRepositorioConsultorios repositori, IUnidadDeTrabajo unidadDeTrabajo)
        {
            this.repositorio = repositorio;
            this.unidadDeTrabajo = unidadDeTrabajo;
        }
        public async Task<Guid> Handle(ComandoCrearConsultorio comando)
        {
            // orquestamos las acciones a realizar

            var consultorio = new Consultorio(comando.Nombre);
            try
            {
                var respuesta = await repositorio.Agregar(consultorio);
                await unidadDeTrabajo.Persistir();
                return respuesta.Id;
            }
            catch (Exception ex) 
            {
                await unidadDeTrabajo.Reversar();
                throw;
            }

            
        }
    }
}
