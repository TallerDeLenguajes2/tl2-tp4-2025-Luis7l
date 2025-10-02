using utils;
using cadeteria.models;
using System.Text.Json;
namespace  persistencia
{
public class AccesoADatosCadetes
{
    public List<Cadete> Obtener()
    {
        var ListadoCadetes = ArchivosUtil.LeerArchivo("Resources/cadetes.json").FirstOrDefault();
        if (string.IsNullOrWhiteSpace(ListadoCadetes))
        {
            return new List<Cadete>();
        }
        var cadetes = JsonSerializer.Deserialize<List<Cadete>>(ListadoCadetes);
        if (cadetes == null)
        {
            return new List<Cadete>();
        }

        return cadetes;
    }
}}