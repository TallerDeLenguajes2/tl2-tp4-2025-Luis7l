using System.Text.Json;
using cadeteria.models;

namespace persistencia;

public interface AccesoDatos
{
    List<string> LeerArchivo(string nombreArchivo);
    Cadeteria CrearCadeteria();
    List<Cadete> CrearCadetes();
}
public class AccesoCsv : AccesoDatos
{

    public Cadeteria CrearCadeteria()
    {
        var datosCsv = LeerArchivo(@"Resources\cadeteria.csv");
        var datos = datosCsv[0].Split(",");
        if (datos.Count() < 2) throw new Exception("No hay datos suficientes para instanciar la cadeteria");

        return new Cadeteria(datos[0], datos[1]);

    }
    public List<Cadete> CrearCadetes()
    {
        var datosCsv = LeerArchivo(@"Resources\cadetes.csv");
        var cadetes = new List<Cadete>();

        foreach (var linea in datosCsv)
        {
            var datos = linea.Split(",");

            if (datos.Count() < 3)
            {
                System.Console.WriteLine($"\n[!] No se pudo cargar el cadete: {linea} - {datos}");
                continue;
            }
            if (!int.TryParse(datos[0], out int id))
                continue;

            cadetes.Add(new Cadete(id, datos[1], datos[2]));
        }

        return cadetes;
    }

    public List<string> LeerArchivo(string nombreArchivo)
    {
        var lineas = new List<string>();

        using (FileStream archivoCsv = new FileStream(nombreArchivo, FileMode.Open))
        {
            using (StreamReader readerCsv = new StreamReader(archivoCsv))
            {
                // salto la cabecera
                readerCsv.ReadLine();

                while (readerCsv.Peek() != -1)
                {
                    var linea = readerCsv.ReadLine();
                    if (!string.IsNullOrWhiteSpace(linea)) lineas.Add(linea);
                }
            }
        }

        return lineas;
    }
}
public class AccesoJson : AccesoDatos
{
    public Cadeteria CrearCadeteria()
    {
        var datosCatedriaJson = LeerArchivo(@"Resources\cadeteria.json").FirstOrDefault();
        if (string.IsNullOrWhiteSpace(datosCatedriaJson))
            throw new Exception("No se pudieron leer los datos de la cadeteria del json");
        var cadeteria = JsonSerializer.Deserialize<Cadeteria>(datosCatedriaJson);
        if (cadeteria == null)
        {
            throw new Exception("Ocurrio un error al deserealizando los datos de la cadeteria");
        }

        return cadeteria;
    }
    public List<Cadete> CrearCadetes()
    {
        var datosCadetesJson = LeerArchivo(@"Resources\cadetes.json").FirstOrDefault();
        if (string.IsNullOrWhiteSpace(datosCadetesJson))
        {
            return new List<Cadete>();
        }
        var cadetes = JsonSerializer.Deserialize<List<Cadete>>(datosCadetesJson);
        if (cadetes == null)
        {
            return new List<Cadete>();
        }

        return cadetes;
    }
    public List<string> LeerArchivo(string nombreArchivo)
    {
        if (!File.Exists(nombreArchivo))
            throw new Exception($"El archivo {nombreArchivo} no existe");

        return new List<string>() { File.ReadAllText(nombreArchivo) };
    }

}

