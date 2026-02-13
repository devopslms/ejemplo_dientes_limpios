using Dientes.Limpios.API.DTOs.Consultorios;
using Dientes.Limpios.Aplicacion.CasosDeUso.Consultorios.Comandos.CrearConsultorio;
using Dientes.Limpios.Aplicacion.Utilidades.Mediador;
using Microsoft.AspNetCore.Mvc;

namespace Dientes.Limpios.API.Controllers
{
    [ApiController]
    [Route("api/consultorios")]
    public class ConsultoriosController : ControllerBase
    {
        private readonly IMediator mediator;

        public ConsultoriosController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] CrearConsultorioDTO crearConsultorioDTO)
        {
            //var comando = new CrearConsultorioComando(
            //    crearConsultorioDTO.Nombre,
            //    crearConsultorioDTO.Direccion,
            //    crearConsultorioDTO.Telefono
            //);
            //var resultado = await mediator.EnviarComandoAsync(comando);
            //if (resultado.EsExitoso)
            //{
            //    return CreatedAtAction(nameof(CrearConsultorio), new { id = resultado.Valor }, null);
            //}
            //else
            //{
            //    return BadRequest(resultado.Errores);
            //}

            var comando = new ComandoCrearConsultorio { Nombre = crearConsultorioDTO.Nombre };
            await mediator.Send(comando);

            return Ok();
        }

        //[HttpPost]
        //public async Task<IActionResult> Post(CrearConsultorioDTO crearConsultorioDTO)
        //{
        //    var comando = new ComandoCrearConsultorio { Nombre = crearConsultorioDTO.Nombre };
        //    await mediator.Send(comando);

        //    return Ok();
        //}
    }
}
