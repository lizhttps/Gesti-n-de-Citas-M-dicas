using Gestión_de_Citas_Médicas.Entidades;
using Gestión_de_Citas_Médicas.Interfaz;
using Gestión_de_Citas_Médicas.Utilidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Gestión_de_Citas_Médicas.Gestores
{
    internal class CitasRegistro
    {
        private List<CitasEntidades> _citas = new List<CitasEntidades>();
        private GestorPaciente _gestor;
        private GestorMedico _gestorMedico;

        public CitasRegistro(GestorPaciente gestorPaciente, GestorMedico gestorMedico)
        {
            _gestor = gestorPaciente;
            _gestorMedico = gestorMedico;
        }
        public void RegistrarCita()
        {
            Console.WriteLine("Inserte la cedula del paciente para agendar Cita:");
            string buscar = Console.ReadLine();
            Paciente p = _gestor.BuscarPorCedula(buscar);
            if (p != null)
            {
                Console.WriteLine("Paciente encontrado: " + p.Nombre + " " + p.Apellido);
                Console.WriteLine("Digite la Fecha y Hora para la Cita (dd/MM/yyyy HH:mm):");
                string fechaTexto = Console.ReadLine();
                DateTime citahora = DateTime.Parse(fechaTexto);

                if (!Validador.FechaValida(citahora))
                {
                    Console.WriteLine("La fecha no puede ser en el pasado.");
                    return;
                }

                List<Medico> medicos = _gestorMedico.ObtenerTodos();
                Console.WriteLine("Seleccione el medico para la cita:");
                for (int i = 0; i < medicos.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + medicos[i].Nombre + " " + medicos[i].Apellido);
                }

                Console.WriteLine("Ingrese el numero del medico:");
                int opcion = int.Parse(Console.ReadLine());
                Medico medicoSeleccionado = medicos[opcion - 1];

                if (!Validador.MedicoDisponible(_citas, medicoSeleccionado, citahora))
                {
                    Console.WriteLine("El medico no está disponible en esa fecha y hora.");
                    return;
                }

                CitasEntidades nuevo = new CitasEntidades();
                nuevo.FechaHora = citahora;
                nuevo.Paciente = p;
                nuevo.Medico = medicoSeleccionado;
                _citas.Add(nuevo);
                Console.WriteLine("Cita registrada exitosamente");
            }
            else
            {
                Console.WriteLine("Paciente no encontrado");
            }
        }

        public void eliminarcita()
        {
            Console.WriteLine("----------------");
            Console.WriteLine("ELIMINAR Cita");
            Console.WriteLine("----------------");
            Console.WriteLine("Introduzca la cedula del paciente");
            string buscar = Console.ReadLine();

            Paciente p = _gestor.BuscarPorCedula(buscar);
            if (p != null)
            {
                Console.WriteLine("Paciente encontrado: " + p.Nombre + " " + p.Apellido);

                foreach (CitasEntidades ci in _citas)
                {
                    if (ci.Paciente.Cedula == buscar)
                    {
                        _citas.Remove(ci);

                        Console.WriteLine("Cita eliminada");
                        return;
                    }
                }

                Console.WriteLine("Cita no encontrada");
            }
        }

        public void ConsultaPaciente()
        {
            Console.WriteLine("Inserte la cedula del paciente para consultar:");
            string buscar = Console.ReadLine();

            Paciente p = _gestor.BuscarPorCedula(buscar);
            if (p != null)
            {
                bool encontrada = false;
                foreach (CitasEntidades ci in _citas)
                {
                    if (ci.Paciente.Cedula == buscar)
                    {
                        Console.WriteLine("Paciente: " + p.Nombre + " " + p.Apellido + " | Cita: " + ci.FechaHora);
                        encontrada = true;
                    }
                }
                if (!encontrada)
                    Console.WriteLine("No tiene citas registradas.");
            }
        }

        public void ConsultaMedico()
        {
            Console.WriteLine("Inserte la cedula del Medico para consultar:");
            string buscar = Console.ReadLine();

            Medico m = _gestorMedico.BuscarPorCedula(buscar);
            if (m != null)
            {
                bool encontrada = false;
                foreach (CitasEntidades ci in _citas)
                {
                    if (ci.Medico.Cedula == buscar)
                    {
                        Console.WriteLine("Medico: " + m.Nombre + " " + m.Apellido + " | Cita: " + ci.FechaHora);
                        encontrada = true;
                    }
                }
                if (!encontrada)
                    Console.WriteLine("No tiene citas registradas.");
            }
        }

        private IRecordatorio _recordatorio = new CorreoRecordatorio();

        public void EnviarRecordatorio()
        {
            Console.WriteLine("Inserte la cedula del paciente:");
            string buscar = Console.ReadLine();
            foreach (CitasEntidades ci in _citas)
            {
                if (ci.Paciente.Cedula == buscar)
                {
                    _recordatorio.EnviarRecordatorio(ci);
                    return;
                }
            }
            Console.WriteLine("No se encontró cita para ese paciente.");
        }
    

    public void ReprogramarCita()
        {
            Console.WriteLine("Inserte la cedula del paciente:");
            string buscar = Console.ReadLine();
            foreach (CitasEntidades ci in _citas)
            {
                if (ci.Paciente.Cedula == buscar)
                {
                    Console.WriteLine("Cita actual: " + ci.FechaHora);
                    Console.WriteLine("Digite la nueva fecha y hora (dd/MM/yyyy HH:mm):");
                    string fechaTexto = Console.ReadLine();
                    ci.FechaHora = DateTime.Parse(fechaTexto);
                    Console.WriteLine("Cita reprogramada exitosamente.");
                    return;
                }
            }
            Console.WriteLine("No se encontró cita para ese paciente.");
        }
    }
}