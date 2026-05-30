using Gestión_de_Citas_Médicas.Entidades;
using Gestión_de_Citas_Médicas.Interfaz;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión_de_Citas_Médicas.Gestores
{
    internal class CorreoRecordatorio : IRecordatorio
    {
        public void EnviarRecordatorio(CitasEntidades cita)
        {
            Console.WriteLine("Recordatorio enviado a: " + cita.Paciente.Email);
            Console.WriteLine("Su cita es el: " + cita.FechaHora);
        }
    }
}