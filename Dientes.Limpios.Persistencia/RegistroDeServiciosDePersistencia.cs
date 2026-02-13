using Dientes.Limpios.Aplicacion.Contratos.Persistencia;
using Dientes.Limpios.Aplicacion.Contratos.Repositorios;
using Dientes.Limpios.Persistencia.Repositorios;
using Dientes.Limpios.Persistencia.UnidadesDeTrabajo;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;

namespace Dientes.Limpios.Persistencia
{
    public static class RegistroDeServiciosDePersistencia
    {
        public static IServiceCollection AgregarServiciosDePersistencia(this IServiceCollection services, IConfiguration configuration)
        //public static IServiceCollection AgregarServiciosDePersistencia(this IServiceCollection services)
        {
            var connectionString = configuration.GetConnectionString("DientesLimpiosConnectionString");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException("No se encontró la cadena de conexión 'DientesLimpiosConnectionString'. Comprueba appsettings.json y el entorno.");
            }
            // Configurar el DbContext con la cadena de conexión
            services.AddDbContext<DientesLimpiosDbContext>(options =>
                options.UseSqlServer(connectionString));
                //options.UseSqlServer("name=DientesLimpiosConnectionString"));
            // Registrar repositorios y unidades de trabajo
            //services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajo>();
            services.AddScoped<IRepositorioConsultorios, RepositorioConsultorios>();
            services.AddScoped<IUnidadDeTrabajo, UnidadDeTrabajoEFCore>();
            return services;
        }
    }
}
