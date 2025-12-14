using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== REGISTRO DE ESTUDIANTE CON CLASES Y ARRAYS (C#) ===");

        // 1. Captura de datos básicos del estudiante
        Console.Write("Ingrese el ID: ");
        string id = Console.ReadLine();

        Console.Write("Ingrese los Nombres: ");
        string nombres = Console.ReadLine();

        Console.Write("Ingrese los Apellidos: ");
        string apellidos = Console.ReadLine();

        Console.Write("Ingrese la Dirección: ");
        string direccion = Console.ReadLine();

        // 2. Creación del array para los 3 teléfonos (Requisito fundamental)
        // Se inicializa un array de strings con un tamaño de 3.
        string[] arrayTelefonos = new string[3]; 

        Console.WriteLine("\n--- Captura de 3 Números de Teléfono ---");
        
        // Bucle para llenar las 3 posiciones del array
        for (int i = 0; i < arrayTelefonos.Length; i++)
        {
            Console.Write($"Ingrese Teléfono {i + 1}: ");
            arrayTelefonos[i] = Console.ReadLine(); 
        }

        // 3. Creación de la instancia de la clase 'Estudiante'
        // Se llama al constructor pasando todos los datos, incluyendo el array de teléfonos.
        Estudiante nuevoEstudiante = new Estudiante(id, nombres, apellidos, direccion, arrayTelefonos);

        // 4. Mostrar el resultado llamando al método de la clase
        nuevoEstudiante.MostrarInformacion();

        Console.WriteLine("\nPresione cualquier tecla para finalizar...");
        Console.ReadKey();
    }
}
