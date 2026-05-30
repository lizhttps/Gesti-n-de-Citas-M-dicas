using Gestión_de_Citas_Médicas.Entidades;
using Gestión_de_Citas_Médicas.Gestores;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestión_de_Citas_Médicas.Menus
{
    internal class MenuMedico
    {
        private GestorMedico _gestor;

        public MenuMedico(GestorMedico gestor)
        {
            _gestor = gestor;
        }

        public void MNMedico()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("  ADMINISTRACION DE MEDICOS ");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Registrar Medico");
                Console.WriteLine("2. Registrar especialidades médicas");
                Console.WriteLine("3. Asignar médico a una especialidad");
                Console.WriteLine("0. Volver");
                Console.WriteLine("==============================");
                Console.Write("Seleccione una opcion: ");
                string tipo = Console.ReadLine();
                switch (tipo)
                {
                    case "1":
                        _gestor.RegistrarMedico();
                        break;
                    case "2":
                        _gestor.EspecialidadRG();
                        break;
                    case "3":
                        _gestor.AsignarESP();
                        break;
                    case "0":
                        volver = true;
                        break;
                    default:
                        Console.WriteLine("Opcion invalida, intente nuevamente.");
                        break;
                }
                if (!volver)
                {
                    Console.WriteLine();
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                }
            }
        }
    }
}

