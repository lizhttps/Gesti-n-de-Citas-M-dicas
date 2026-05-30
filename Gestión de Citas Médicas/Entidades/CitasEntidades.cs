using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión_de_Citas_Médicas.Entidades
{
    internal class CitasEntidades
    {
        public DateTime FechaHora { get; set; }
        
        public string cita {  get; set; }
        public Paciente Paciente { get; set; }
        public Medico Medico { get; set; }
    }
}
