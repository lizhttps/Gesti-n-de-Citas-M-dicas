using Gestión_de_Citas_Médicas.Gestores;
using Gestión_de_Citas_Médicas.Menus;
using System;

class program
{
    static void Main()
    {
        GestorPaciente gestorPaciente = new GestorPaciente();
        GestorMedico gestorMedico = new GestorMedico();

        MenuPaciente mpc = new MenuPaciente(gestorPaciente);
        MenuMedico mdc = new MenuMedico(gestorMedico);
        MenuCitas mcct = new MenuCitas(gestorPaciente, gestorMedico);
        bool salir = false;


        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("==============================");
            Console.WriteLine("   SISTEMA DE CITAS MEDICAS  ");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Gestionar Pacientes");
            Console.WriteLine("2. Gestionar Medicos");
            Console.WriteLine("3. Administracion de Citas");
            Console.WriteLine("0. Salir");
            Console.WriteLine("==============================");
            Console.Write("Seleccione una opcion: ");
            string opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    mpc.MNPaciente();
                    break;
                case "2":
                    mdc.MNMedico();
                    break;
                case "3":
                    mcct.MNCitas();
                    break;
                case "0":
                    salir = true;
                    Console.WriteLine("Hasta luego!");
                    break;
                default:
                    Console.WriteLine("Opcion invalida, intente nuevamente.");
                    Console.WriteLine();
                    Console.WriteLine("Presione una tecla para continuar...");
                    Console.ReadKey();
                    break;
            }
        }
    }
}