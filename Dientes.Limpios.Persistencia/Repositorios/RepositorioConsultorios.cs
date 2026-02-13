using Dientes.Limpios.Aplicacion.Contratos.Repositorios;
using Dientes.Limpios.Dominio.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace Dientes.Limpios.Persistencia.Repositorios
{
    public class RepositorioConsultorios: Repositorio<Consultorio>, IRepositorioConsultorios
    {
       public RepositorioConsultorios(DientesLimpiosDbContext context) 
            :base(context)
        {
        }
    }
}
