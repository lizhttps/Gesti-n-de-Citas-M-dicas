using Gestión_de_Citas_Médicas.Entidades;
using Gestión_de_Citas_Médicas.Utilidades;
using System;
using System.Collections.Generic;


namespace Gestión_de_Citas_Médicas.Gestores
{
    internal class GestorPaciente
    {
        private List<Paciente> _pacientes = new List<Paciente>();

        public void RegistrarPaciente()
        {
            Console.WriteLine("Registrar Nombre:");
            string nombre = Console.ReadLine();
            Console.WriteLine("Registrar Apellido:");
            string apellido = Console.ReadLine();
            Console.WriteLine("Cedula:");
            string cedula = Console.ReadLine();
            Console.WriteLine("Telefono:");
            string telefono = Console.ReadLine();
            Console.WriteLine("Email:");
            string email = Console.ReadLine();

            if (!Validador.ValidarCampos(nombre, apellido, cedula, telefono, email))
            {
                Console.WriteLine("Todos los campos son obligatorios");
                return;
            }

            Paciente nuevo = new Paciente();
            nuevo.Nombre = nombre;
            nuevo.Apellido = apellido;
            nuevo.Cedula = cedula;
            nuevo.Telefono = telefono;
            nuevo.Email = email;
            _pacientes.Add(nuevo);
            Console.WriteLine("Paciente registrado exitosamente");
        }

        public Paciente BuscarPorCedula(string cedula)
        {
            foreach (Paciente p in _pacientes)
            {
                if (p.Cedula == cedula)
                    return p;
            }
            return null;
        }
    }
}