using System;

// Clase Estudiante
class Estudiante
{
    // Atributos
    public int Id;
    public string Nombres;
    public string Apellidos;
    public string Direccion;

    // Array para almacenar los números de teléfono
    public string[] Telefonos = new string[3];

    // Método para mostrar los datos del estudiante
    public void MostrarDatos()
    {
        Console.WriteLine("=== DATOS DEL ESTUDIANTE ===");
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Nombres: {Nombres}");
        Console.WriteLine($"Apellidos: {Apellidos}");
        Console.WriteLine($"Dirección: {Direccion}");

        Console.WriteLine("Teléfonos:");
        for (int i = 0; i < Telefonos.Length; i++)
        {
            Console.WriteLine($"Teléfono {i + 1}: {Telefonos[i]}");
        }
    }
}

class Program
{
    static void Main()
    {
        // Crear objeto de la clase Estudiante
        Estudiante est = new Estudiante();

        // Ingreso de datos
        Console.Write("Ingrese ID: ");
        est.Id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese nombres: ");
        est.Nombres = Console.ReadLine();

        Console.Write("Ingrese apellidos: ");
        est.Apellidos = Console.ReadLine();

        Console.Write("Ingrese dirección: ");
        est.Direccion = Console.ReadLine();

        // Ingreso de teléfonos usando un array
        for (int i = 0; i < est.Telefonos.Length; i++)
        {
            Console.Write($"Ingrese teléfono {i + 1}: ");
            est.Telefonos[i] = Console.ReadLine();
        }

        Console.Clear();

        // Mostrar los datos
        est.MostrarDatos();

        Console.ReadKey();
    }
}