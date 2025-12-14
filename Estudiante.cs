using System;

// 1. Clase que modela los datos del estudiante (Requerimiento de POO)
public class Estudiante
{
    // Propiedades o atributos del estudiante
    public string ID { get; set; }
    public string Nombres { get; set; }
    public string Apellidos { get; set; }
    public string Direccion { get; set; }
    
    // El requisito pide usar un ARREGLO (array) para los números de teléfono.
    public string[] Telefonos { get; set; } // Array de strings para los 3 números

    // Constructor de la clase
    public Estudiante(string id, string nombres, string apellidos, string direccion, string[] telefonos)
    {
        this.ID = id;
        this.Nombres = nombres;
        this.Apellidos = apellidos;
        this.Direccion = direccion;
        this.Telefonos = telefonos; 
    }

    // Método para mostrar toda la información del estudiante
    public void MostrarInformacion()
    {
        Console.WriteLine("\n--- DATOS DEL ESTUDIANTE REGISTRADO ---");
        Console.WriteLine($"ID: {ID}");
        Console.WriteLine($"Nombres: {Nombres}");
        Console.WriteLine($"Apellidos: {Apellidos}");
        Console.WriteLine($"Dirección: {Direccion}");
        
        Console.WriteLine("\n--- Números de Teléfono (Almacenados en Array) ---");
        
        // Iteramos sobre el arreglo 'Telefonos' para listar cada número
        for (int i = 0; i < Telefonos.Length; i++)
        {
            Console.WriteLine($"  Teléfono {i + 1}: {Telefonos[i]}");
        }
        Console.WriteLine("------------------------------------------");
    }
}