using System;
using System.Collections.Generic;
using System.Diagnostics;

class Persona
{
    public string Nombre { get; set; }
    public string Cedula { get; set; }
    public int Edad { get; set; }
    public int NumeroAsiento { get; set; }

    public Persona(string nombre, string cedula, int edad)
    {
        Nombre = nombre;
        Cedula = cedula;
        Edad = edad;
        NumeroAsiento = 0;
    }

    public void MostrarDatos()
    {
        Console.WriteLine("----------------------------------");
        Console.WriteLine("Nombre: " + Nombre);
        Console.WriteLine("Cedula: " + Cedula);
        Console.WriteLine("Edad: " + Edad);
        Console.WriteLine("Asiento asignado: " + NumeroAsiento);
        Console.WriteLine("----------------------------------");
    }
}

class Program
{
    static Queue<Persona> colaPersonas = new Queue<Persona>();
    static List<Persona> asientosAsignados = new List<Persona>();
    static int totalAsientos = 30;
    static int siguienteAsiento = 1;

    static void Main()
    {
        int opcion;

        do
        {
            Console.WriteLine("\n==============================================");
            Console.WriteLine(" SISTEMA DE ASIGNACION DE ASIENTOS - ATRACCION ");
            Console.WriteLine("==============================================");
            Console.WriteLine("1. Registrar persona en la cola");
            Console.WriteLine("2. Asignar asiento");
            Console.WriteLine("3. Mostrar personas en espera");
            Console.WriteLine("4. Mostrar asientos asignados");
            Console.WriteLine("5. Consultar asiento por nombre");
            Console.WriteLine("6. Reporte general");
            Console.WriteLine("7. Salir");
            Console.Write("Seleccione una opcion: ");

            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarPersona();
                    break;
                case 2:
                    AsignarAsiento();
                    break;
                case 3:
                    MostrarPersonasEnEspera();
                    break;
                case 4:
                    MostrarAsientosAsignados();
                    break;
                case 5:
                    ConsultarAsientoPorNombre();
                    break;
                case 6:
                    ReporteGeneral();
                    break;
                case 7:
                    Console.WriteLine("Saliendo del sistema...");
                    break;
                default:
                    Console.WriteLine("Opcion incorrecta. Intente nuevamente.");
                    break;
            }

        } while (opcion != 7);
    }

    static void RegistrarPersona()
    {
        if (asientosAsignados.Count >= totalAsientos)
        {
            Console.WriteLine("\nTodos los asientos ya fueron vendidos.");
            return;
        }

        Console.WriteLine("\n=== REGISTRO DE PERSONA EN LA COLA ===");

        Console.Write("Ingrese nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese cedula: ");
        string cedula = Console.ReadLine();

        Console.Write("Ingrese edad: ");
        int edad = int.Parse(Console.ReadLine());

        Persona persona = new Persona(nombre, cedula, edad);
        colaPersonas.Enqueue(persona);

        Console.WriteLine("\nPersona registrada correctamente en la cola.");
    }

    static void AsignarAsiento()
    {
        Stopwatch tiempo = new Stopwatch();
        tiempo.Start();

        Console.WriteLine("\n=== ASIGNACION DE ASIENTO ===");

        if (asientosAsignados.Count >= totalAsientos)
        {
            Console.WriteLine("No hay asientos disponibles. Todos los asientos fueron vendidos.");
            tiempo.Stop();
            Console.WriteLine("Tiempo de ejecucion: " + tiempo.Elapsed.TotalMilliseconds + " ms");
            return;
        }

        if (colaPersonas.Count == 0)
        {
            Console.WriteLine("No existen personas en la cola de espera.");
            tiempo.Stop();
            Console.WriteLine("Tiempo de ejecucion: " + tiempo.Elapsed.TotalMilliseconds + " ms");
            return;
        }

        Persona persona = colaPersonas.Dequeue();
        persona.NumeroAsiento = siguienteAsiento;
        asientosAsignados.Add(persona);
        siguienteAsiento++;

        Console.WriteLine("Asiento asignado correctamente.");
        Console.WriteLine("Persona atendida: " + persona.Nombre);
        Console.WriteLine("Numero de asiento: " + persona.NumeroAsiento);

        tiempo.Stop();
        Console.WriteLine("Tiempo de ejecucion: " + tiempo.Elapsed.TotalMilliseconds + " ms");
    }

    static void MostrarPersonasEnEspera()
    {
        Console.WriteLine("\n=== PERSONAS EN ESPERA ===");

        if (colaPersonas.Count == 0)
        {
            Console.WriteLine("No existen personas en la cola.");
        }
        else
        {
            int posicion = 1;

            foreach (Persona persona in colaPersonas)
            {
                Console.WriteLine("Posicion en cola: " + posicion);
                Console.WriteLine("Nombre: " + persona.Nombre);
                Console.WriteLine("Cedula: " + persona.Cedula);
                Console.WriteLine("Edad: " + persona.Edad);
                Console.WriteLine("----------------------------------");
                posicion++;
            }
        }
    }

    static void MostrarAsientosAsignados()
    {
        Console.WriteLine("\n=== ASIENTOS ASIGNADOS ===");

        if (asientosAsignados.Count == 0)
        {
            Console.WriteLine("No existen asientos asignados.");
        }
        else
        {
            foreach (Persona persona in asientosAsignados)
            {
                persona.MostrarDatos();
            }
        }
    }

    static void ConsultarAsientoPorNombre()
    {
        Console.WriteLine("\n=== CONSULTAR ASIENTO POR NOMBRE ===");

        Console.Write("Ingrese el nombre de la persona: ");
        string nombre = Console.ReadLine();

        bool encontrado = false;

        foreach (Persona persona in asientosAsignados)
        {
            if (persona.Nombre.ToLower() == nombre.ToLower())
            {
                Console.WriteLine("\nPersona encontrada.");
                persona.MostrarDatos();
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontro una persona con ese nombre en los asientos asignados.");
        }
    }

    static void ReporteGeneral()
    {
        Console.WriteLine("\n=== REPORTE GENERAL ===");
        Console.WriteLine("Total de asientos disponibles: " + totalAsientos);
        Console.WriteLine("Asientos vendidos: " + asientosAsignados.Count);
        Console.WriteLine("Asientos libres: " + (totalAsientos - asientosAsignados.Count));
        Console.WriteLine("Personas en espera: " + colaPersonas.Count);

        if (asientosAsignados.Count == totalAsientos)
        {
            Console.WriteLine("Estado: Todos los asientos fueron vendidos.");
        }
        else
        {
            Console.WriteLine("Estado: Aun existen asientos disponibles.");
        }
    }
}