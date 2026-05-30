using Gestión_de_Citas_Médicas.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión_de_Citas_Médicas.Interfaz
{
    internal interface IRecordatorio
    {
        void EnviarRecordatorio(CitasEntidades cita);
    }
}
