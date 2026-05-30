using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Gestión_de_Citas_Médicas.Gestores;


namespace Gestión_de_Citas_Médicas.Menus
{
    internal class MenuPaciente 
    {

        private GestorPaciente _gestor;

        public MenuPaciente(GestorPaciente gestor)
        {
            _gestor = gestor;
        }
        public void MNPaciente()
        {

          
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("  ADMINISTRACION DE PACIENTES ");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Registrar Paciente");
                Console.WriteLine("0. Volver");
                Console.WriteLine("==============================");
                Console.Write("Seleccione una opcion: ");
                string tipo = Console.ReadLine();
                switch (tipo)
                {
                    case "1":
                        _gestor.RegistrarPaciente();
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