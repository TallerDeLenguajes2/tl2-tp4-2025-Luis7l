using System.Text.Json.Serialization;

namespace cadeteria.models;

public class InformeCadete {

    private Cadete datosCadete;
    private int numeroViajes;
    private double montoGanado;

    public InformeCadete(Cadete datosCadete, int numeroViajes, double montoGanado)
    {
        this.datosCadete = datosCadete;
        this.numeroViajes = numeroViajes;
        this.montoGanado = montoGanado;
    }

    [JsonPropertyName("datos_cadete")]
    public Cadete DatosCadete { get => datosCadete; }
    [JsonPropertyName("total_viajes")]
    public int NumeroViajes { get => numeroViajes; }
    [JsonPropertyName("monto_ganado")]
    public double MontoGanado { get => montoGanado; }
}