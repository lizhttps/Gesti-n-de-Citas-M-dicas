using Gestión_de_Citas_Médicas.Entidades;
using Gestión_de_Citas_Médicas.Entidades;
using Gestión_de_Citas_Médicas.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Gestión_de_Citas_Médicas.Gestores
{
    internal class GestorMedico
    {
        private List<Medico> _medicos = new List<Medico>();
        private List<especialidadENTI> _especialidades = new List<especialidadENTI>();

        public void RegistrarMedico()
        {
            Console.WriteLine("Registrar Nombre:");
            string nombre = Console.ReadLine();
            Console.WriteLine("Registrar Apellido:");
            string apellido = Console.ReadLine();
            Console.WriteLine("Cedula:");
            string cedula = Console.ReadLine();
            Console.WriteLine("Telefono:");
            string telefono = Console.ReadLine();

            if (!Validador.ValidarCampos(nombre, apellido, cedula, telefono))
            {
                Console.WriteLine("Todos los campos son obligatorios.");
                return;
            }

            Medico nuevo = new Medico();
            nuevo.Nombre = nombre;
            nuevo.Apellido = apellido;
            nuevo.Cedula = cedula;
            nuevo.Telefono = telefono;
            _medicos.Add(nuevo);
            Console.WriteLine("Medico registrado exitosamente.");
        }
        public void EspecialidadRG()
        {
            Console.WriteLine("Registrar Nombre de la Especialidad:");
            string nombre = Console.ReadLine();
            especialidadENTI nueva = new especialidadENTI();
            nueva.EspecialidadNombre = nombre;
            _especialidades.Add(nueva);
            Console.WriteLine("Especialidad registrada exitosamente.");
        }

        public Medico BuscarPorCedula(string cedula)
        {
            foreach (Medico m in _medicos)
            {
                if (m.Cedula == cedula)
                    return m;
            }
            return null;
        }

        public List<Medico> ObtenerTodos()
        {
            return _medicos;
        }
        public void AsignarESP()
        {
            Console.WriteLine("Digite el numero del cedula del medico a asignar:");
            string buscar = Console.ReadLine();

            foreach (Medico m in _medicos)
            {
                if (m.Cedula == buscar)
                {
                    Console.WriteLine("El Medico seleccionado es: " + m.Nombre + " " + m.Apellido);

                    Console.WriteLine("Especialidades disponibles:");
                    for (int i = 0; i < _especialidades.Count; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + _especialidades[i].EspecialidadNombre);
                    }

                    Console.WriteLine("Seleccione el numero de la especialidad:");
                    int asignar = int.Parse(Console.ReadLine());
                    m.Especialidad = _especialidades[asignar - 1];

                    Console.WriteLine("Especialidad asignada exitosamente.");
                }
            }
        }
    }
}

