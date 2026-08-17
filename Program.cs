using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaClinica
{
    
    public class Paciente
    {
        public string Id { get; set; }
        public string NombreCompleto { get; set; }
        public int Edad { get; set; }
        public string Sexo { get; set; }
        public string Diagnostico { get; set; }
        public DateTime FechaIngreso { get; set; }

       
        public override string ToString()
        {
            return $"ID/Cédula: {Id} | Nombre: {NombreCompleto} | Edad: {Edad} | Sexo: {Sexo} | Diagnóstico: {Diagnostico} | Ingreso: {FechaIngreso:dd/MM/yyyy}";
        }
    }

    
    public class GestorPacientes
    {
       
        private List<Paciente> listaPacientes;

        public GestorPacientes()
        {
            listaPacientes = new List<Paciente>();
        }

        public bool RegistrarPaciente(Paciente nuevoPaciente)
        {
            if (ExisteId(nuevoPaciente.Id))
                return false; 

            listaPacientes.Add(nuevoPaciente);
            return true;
        }
        
        
        public List<Paciente> ObtenerTodos()
        {
            return listaPacientes;
        }

        
        public List<Paciente> Buscar(string criterio)
        {
           
            return listaPacientes.Where(p =>
                p.Id.Equals(criterio, StringComparison.OrdinalIgnoreCase) ||
                p.NombreCompleto.Contains(criterio, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        public Paciente ObtenerPorId(string id)
        {
            return listaPacientes.FirstOrDefault(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }

     
        public void ActualizarPaciente(Paciente paciente, string nuevoNombre, int nuevaEdad, string nuevoSexo, string nuevoDiagnostico)
        {
            paciente.NombreCompleto = nuevoNombre;
            paciente.Edad = nuevaEdad;
            paciente.Sexo = nuevoSexo;
            paciente.Diagnostico = nuevoDiagnostico;
        }

        public void EliminarPaciente(Paciente paciente)
        {
            listaPacientes.Remove(paciente);
        }

       
        public bool ExisteId(string id)
        {
            return listaPacientes.Any(p => p.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
        }
    }

    
    class Program
    {
        static GestorPacientes gestor = new GestorPacientes();

        static void Main(string[] args)
        {
            bool salir = false;

            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("    SISTEMA DE GESTIÓN DE PACIENTES     ");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Registrar nuevo paciente");
                Console.WriteLine("2. Listar todos los pacientes");
                Console.WriteLine("3. Buscar paciente por ID o nombre");
                Console.WriteLine("4. Actualizar datos de un paciente");
                Console.WriteLine("5. Eliminar un paciente");
                Console.WriteLine("6. Salir del sistema");
                Console.WriteLine("========================================");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        ManejarBucleOperacion(RegistrarUI, "registrar");
                        break;
                    case "2":
                        ManejarBucleOperacion(ListarUI, "listar");
                        break;
                    case "3":
                        ManejarBucleOperacion(BuscarUI, "buscar");
                        break;
                    case "4":
                        ManejarBucleOperacion(ActualizarUI, "actualizar");
                        break;
                    case "5":
                        ManejarBucleOperacion(EliminarUI, "eliminar");
                        break;
                    case "6":
                        salir = true;
                        Console.WriteLine("\nSaliendo del sistema... ¡Hasta luego!");
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Presione Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void ManejarBucleOperacion(Action operacion, string nombreAccion)
        {
            bool continuar = true;
            while (continuar)
            {
                Console.Clear();
                operacion.Invoke(); 

                Console.Write($"\n¿Desea {nombreAccion} otro paciente? (S/N): ");
                string respuesta = Console.ReadLine().Trim().ToUpper();

                if (respuesta != "S")
                {
                    continuar = false;
                }
            }
        }

        static void RegistrarUI()
        {
            Console.WriteLine("--- REGISTRO DE PACIENTE ---");

            Console.Write("Ingrese ID o Cédula: ");
            string id = Console.ReadLine().Trim();

                       if (string.IsNullOrEmpty(id))
            {
                Console.WriteLine("Error: El ID no puede estar vacío.");
                return;
            }
            if (gestor.ExisteId(id))
            {
                Console.WriteLine("Error: Ya existe un paciente registrado con ese ID.");
                return;
            }

            Console.Write("Nombre completo: ");
            string nombre = Console.ReadLine().Trim();

            
            Console.Write("Edad: ");
            if (!int.TryParse(Console.ReadLine(), out int edad) || edad < 0)
            {
                Console.WriteLine("Error: Debe ingresar una edad numérica válida.");
                return;
            }

            Console.Write("Sexo (M/F): ");
            string sexo = Console.ReadLine().Trim();

            Console.Write("Diagnóstico principal: ");
            string diagnostico = Console.ReadLine().Trim();

            Paciente nuevoPaciente = new Paciente
            {
                Id = id,
                NombreCompleto = string.IsNullOrEmpty(nombre) ? "Desconocido" : nombre,
                Edad = edad,
                Sexo = string.IsNullOrEmpty(sexo) ? "No especificado" : sexo,
                Diagnostico = string.IsNullOrEmpty(diagnostico) ? "No especificado" : diagnostico,
                FechaIngreso = DateTime.Now 
            };

            if (gestor.RegistrarPaciente(nuevoPaciente))
            {
                Console.WriteLine("\n¡Paciente registrado exitosamente!");
            }
        }

        static void ListarUI()
        {
            Console.WriteLine("--- LISTADO DE PACIENTES ---");
            var pacientes = gestor.ObtenerTodos();

            if (pacientes.Count == 0)
            {
                Console.WriteLine("No hay pacientes registrados en el sistema.");
                return;
            }

            foreach (var p in pacientes)
            {
                Console.WriteLine(p.ToString());
            }
        }

        static void BuscarUI()
        {
            Console.WriteLine("--- BUSCAR PACIENTE ---");
            Console.Write("Ingrese ID o Nombre a buscar: ");
            string criterio = Console.ReadLine().Trim();

            var resultados = gestor.Buscar(criterio);

            if (resultados.Count == 0)
            {
                Console.WriteLine("\nNo se encontraron pacientes que coincidan con el criterio.");
            }
            else
            {
                Console.WriteLine($"\nSe encontraron {resultados.Count} resultado(s):");
                foreach (var p in resultados)
                {
                    Console.WriteLine(p.ToString());
                }
            }
        }

        static void ActualizarUI()
        {
            Console.WriteLine("--- ACTUALIZAR DATOS DE PACIENTE ---");
            Console.Write("Ingrese el ID del paciente a modificar: ");
            string id = Console.ReadLine().Trim();

            Paciente paciente = gestor.ObtenerPorId(id);

            if (paciente == null)
            {
                Console.WriteLine("\nError: Paciente no encontrado.");
                return;
            }

            Console.WriteLine($"\nPaciente actual: {paciente.NombreCompleto}");
            Console.WriteLine("(Deje el campo en blanco y presione Enter para mantener el valor actual)");

            Console.Write($"Nuevo Nombre [{paciente.NombreCompleto}]: ");
            string inputNombre = Console.ReadLine().Trim();
            string nuevoNombre = string.IsNullOrEmpty(inputNombre) ? paciente.NombreCompleto : inputNombre;

            Console.Write($"Nueva Edad [{paciente.Edad}]: ");
            string inputEdad = Console.ReadLine().Trim();
            int nuevaEdad = paciente.Edad;
            if (!string.IsNullOrEmpty(inputEdad))
            {
                int.TryParse(inputEdad, out nuevaEdad);
            }

            Console.Write($"Nuevo Sexo [{paciente.Sexo}]: ");
            string inputSexo = Console.ReadLine().Trim();
            string nuevoSexo = string.IsNullOrEmpty(inputSexo) ? paciente.Sexo : inputSexo;

            Console.Write($"Nuevo Diagnóstico [{paciente.Diagnostico}]: ");
            string inputDiagnostico = Console.ReadLine().Trim();
            string nuevoDiagnostico = string.IsNullOrEmpty(inputDiagnostico) ? paciente.Diagnostico : inputDiagnostico;

            gestor.ActualizarPaciente(paciente, nuevoNombre, nuevaEdad, nuevoSexo, nuevoDiagnostico);
            Console.WriteLine("\n¡Datos del paciente actualizados exitosamente!");
        }

        static void EliminarUI()
        {
            Console.WriteLine("--- ELIMINAR PACIENTE ---");
            Console.Write("Ingrese el ID del paciente a dar de baja: ");
            string id = Console.ReadLine().Trim();

            Paciente paciente = gestor.ObtenerPorId(id);

            if (paciente == null)
            {
                Console.WriteLine("\nError: Paciente no encontrado.");
                return;
            }

            Console.WriteLine($"\nSe ha encontrado a: {paciente.NombreCompleto} (Diagnóstico: {paciente.Diagnostico})");
            Console.Write("¿Está seguro que desea eliminar este registro permanentemente? (S/N): ");

            string confirmacion = Console.ReadLine().Trim().ToUpper();

            if (confirmacion == "S")
            {
                gestor.EliminarPaciente(paciente);
                Console.WriteLine("\nRegistro eliminado correctamente.");
            }
            else
            {
                Console.WriteLine("\nOperación cancelada. El paciente no fue eliminado.");
            }
        }
    }
}
