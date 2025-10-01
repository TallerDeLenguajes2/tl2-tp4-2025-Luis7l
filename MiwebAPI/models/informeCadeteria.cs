using System.Text.Json.Serialization;

namespace cadeteria.models;

public class InformeCadeteria {

    private Cadeteria datosCadeteria;
    private List<InformeCadete> datosCadetes;
    private double promedioViajes;
    private int totalViajes;

    public InformeCadeteria(Cadeteria datosCadeteria)
    {
        this.datosCadeteria = datosCadeteria;

        datosCadetes = new List<InformeCadete>();
        totalViajes = 0;
    }

    [JsonPropertyName("total_viajes_registrados")]
    public int TotalViajes { get => totalViajes; }
    [JsonPropertyName("promedio_viajes_por_cadete")]
    public double PromedioViajes { get => promedioViajes; }
    [JsonPropertyName("datos_cadetes")]
    public List<InformeCadete> DatosCadetes { get => datosCadetes; }

    public InformeCadeteria Generar() {
        int totalCadetes = datosCadeteria.listadoCadetes.Count();

        foreach (var cadete in datosCadeteria.listadoCadetes) 
        {
            var pedidosCadete = datosCadeteria.BuscarPedidos(cadete.id);

            datosCadetes.Add(new InformeCadete(cadete, 
                                               pedidosCadete.Count(), 
                                               datosCadeteria.JornalACobrar(cadete.id)));
            totalViajes += pedidosCadete.Count();
        }

        promedioViajes = totalViajes / totalCadetes;
        return this;
    }
}