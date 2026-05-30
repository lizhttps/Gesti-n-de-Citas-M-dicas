using Gestión_de_Citas_Médicas.Gestores;
using System;

namespace Gestión_de_Citas_Médicas.Menus
{
    internal class MenuCitas
    {
        private CitasRegistro _citas;

        public MenuCitas(GestorPaciente gestorPaciente, GestorMedico gestorMedico)
        {
            _citas = new CitasRegistro(gestorPaciente, gestorMedico);
        }

        public void MNCitas()
        {
            bool volver = false;
            while (!volver)
            {
                Console.Clear();
                Console.WriteLine("==============================");
                Console.WriteLine("  ADMINISTRACION DE CITAS ");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Agendar Cita Medica");
                Console.WriteLine("2. Reprogramar Cita");
                Console.WriteLine("3. Consultar Citas por Paciente");
                Console.WriteLine("4. Consultar Citas por Médico");
                Console.WriteLine("5. Enviar Recordatorio de Cita");
                Console.WriteLine("6. Cancelar Cita");
                Console.WriteLine("0. Volver");
                Console.WriteLine("==============================");
                Console.Write("Seleccione una opcion: ");
                string tipo = Console.ReadLine();
                switch (tipo)
                {
                    case "1":
                        _citas.RegistrarCita();
                        break;
                    case "2":
                        _citas.ReprogramarCita();
                        break;
                    case "3":
                        _citas.ConsultaPaciente();
                        break;
                    case "4":
                        _citas.ConsultaMedico();
                        break;
                    case "5":
                        _citas.EnviarRecordatorio();
                        break;
                    case "6":
                        _citas.eliminarcita();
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