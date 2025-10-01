using System.Text.Json.Serialization;

namespace cadeteria.models;

public class Cliente
{
    private string nombre;
    private string direccion;
    private string telefono;
    private string referencias;
    [JsonConstructor]
    public Cliente(string nombre, string direccion, string telefono, string referencias)
    {
        this.direccion = direccion;
        this.nombre = nombre;
        this.telefono = telefono;
        this.referencias = referencias;

    }
   


    [JsonPropertyName("nombre")]
    public string Nombre { get => nombre; set => nombre = value; }
    [JsonPropertyName("direccion")]
    public string Direccion { get => direccion; set => direccion = value; }
    [JsonPropertyName("telefono")]
    public string Telefono { get => telefono; set => telefono = value; }
    [JsonPropertyName("datos_referencia")]
    public string Referencias { get => referencias; set => referencias = value; }


    public static Cliente darDeAltaCliente()
    {

        Console.WriteLine("Ingrese el nombre del cliente");
        string nombre = Console.ReadLine();

        Console.WriteLine("Ingrese la direccion del cliente");
        string direccion = Console.ReadLine();

        Console.WriteLine("Exprese algunos datos sobre el domocilio a tener en cuenta");
        string referencias = Console.ReadLine();

        Console.WriteLine("Ingrese su numero telefonico");
        string telefono = Console.ReadLine();
        Cliente cliente = new Cliente(nombre, direccion, telefono, referencias);
        cliente.guardarCsv();
        return cliente;
    }
    public void guardarCsv(string RutaArchivo =
        @"C:\Users\luisl\OneDrive\Documentos\Facultad\Taller\tl2-tp1-2025-Luis7l\clientes.csv")
    {
        bool archivoExiste = File.Exists(RutaArchivo);
        using (StreamWriter sw = new StreamWriter(RutaArchivo, append: true))
        {
            if (!archivoExiste)
            {
                sw.WriteLine("Nombre,Direccion,referencias,Telefono");
            }
            sw.WriteLine($"{nombre},{direccion},{referencias},{telefono}");
        }
    }
    public override string ToString()
    {
        return $"CLIENTE:\n\t* nombre: {nombre} \n\t* teléfono: {telefono} \n\t* dirección: {direccion} ({referencias})";
    }
}

