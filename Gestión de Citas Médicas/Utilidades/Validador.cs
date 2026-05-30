using Gestión_de_Citas_Médicas.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión_de_Citas_Médicas.Utilidades
{
    internal class Validador
    {
        public static bool campovacio(string valor)
        {
            return string.IsNullOrEmpty(valor);
        }


        public static bool ValidarCampos(params string[] campos)
        {
            foreach (string campo in campos)
            {
                if (string.IsNullOrEmpty(campo))
                    return false;
            }
            return true;
        }

        public static bool FechaValida(DateTime fecha)
        {
            return fecha > DateTime.Now;
        }

        public static bool MedicoDisponible(List<CitasEntidades> citas, Medico medico, DateTime fecha)
        {
            foreach (CitasEntidades ci in citas)
            {
                if (ci.Medico.Cedula == medico.Cedula && ci.FechaHora == fecha)
                    return false;
            }
            return true;
        }
    }
}