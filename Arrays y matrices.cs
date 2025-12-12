using System;

class Program
{
    static void Main(string[] args)
    {
        // Crear variables para los datos del estudiante
        int id;
        string nombres, apellidos, direccion;
        string[] telefonos = new string[3];

        Console.WriteLine("=== Registro de Estudiante ===");

        // Solicitar datos básicos
        Console.Write("Ingrese el ID del estudiante: ");
        id = int.Parse(Console.ReadLine());

        Console.Write("Ingrese los nombres: ");
        nombres = Console.ReadLine();

        Console.Write("Ingrese los apellidos: ");
        apellidos = Console.ReadLine();

        Console.Write("Ingrese la dirección: ");
        direccion = Console.ReadLine();

        // Solicitar números de teléfono usando un array
        Console.WriteLine("\nIngrese los 3 números de teléfono:");
        for (int i = 0; i < telefonos.Length; i++)
        {
            Console.Write($"Teléfono {i + 1}: ");
            telefonos[i] = Console.ReadLine();
        }

        // Mostrar datos ingresados
        Console.WriteLine("\n=== Datos Registrados ===");
        Console.WriteLine($"ID: {id}");
        Console.WriteLine($"Nombres: {nombres}");
        Console.WriteLine($"Apellidos: {apellidos}");
        Console.WriteLine($"Dirección: {direccion}");
        Console.WriteLine("Teléfonos:");
        for (int i = 0; i < telefonos.Length; i++)
        {
            Console.WriteLine($"  {i + 1}: {telefonos[i]}");
        }

        Console.WriteLine("\nRegistro completado correctamente.");
    }
}
