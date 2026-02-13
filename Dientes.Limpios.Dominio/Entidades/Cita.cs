using Dientes.Limpios.Dominio.Enums;
using Dientes.Limpios.Dominio.ObjetosDeValor;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Dientes.Limpios.Dominio.Entidades
{
    public class Cita
    {
        public Guid Id { get; private set; }
        public Guid PacienteId { get; private set; }
        public Guid DentistaId { get; private set; }
        public Guid ConsultorioId { get; private set; }
        public EstadoCita Estado { get; private set; }
        public IntervaloDeTiempo IntervaloDeTiempo { get; private set; }
        public Paciente? Paciente { get; private set; }
        public Dentista? Dentista { get; private set; }
        public Consultorio? Consultorio { get; private set; }

        public Cita(Guid pacienteId, Guid dentistaId, Guid consultorioId, IntervaloDeTiempo intervaloDeTiempo)
        {
            //if(fechaInicio > fechaFin)
            //{
            //    throw new ExcepcionDeReglaDeNegocio($"La fecha de einicio no puede ser posterior a la fecha fin");
            //}

            if (intervaloDeTiempo.Inicio < DateTime.UtcNow)
            {
                throw new ExcepcionDeReglaDeNegocio($"La fecha de inicio no puede ser anterior a la fecha actual");
            }

            PacienteId = pacienteId;
            DentistaId = dentistaId;
            ConsultorioId = consultorioId;
            IntervaloDeTiempo = intervaloDeTiempo;
            Estado = EstadoCita.Programada;
            Id = Guid.CreateVersion7();

        }
        public void Cancelar()
        {
            if (Estado != EstadoCita.Programada)
            {
                throw new ExcepcionDeReglaDeNegocio("Solo se peuden cancelar citas programadas.");
            }
            Estado = EstadoCita.Cancelada;
        }

        public void Completar()
        {
            if (Estado != EstadoCita.Programada)
            {
                throw new ExcepcionDeReglaDeNegocio("Solo se peuden cancelar citas programadas.");
            }
            Estado = EstadoCita.Completada;
        }
    }
}
