using System;
using System.Reflection.Metadata;
using System.Security.AccessControl;
using System.Text.Json.Serialization;

namespace cadeteria.models;

public class Pedidos
{
    private static int contadorPedidos = 2000; // 🔹 empieza en 2000 y se incrementa solo

    private int Nro;
    private string Obs;
    private Cliente cliente;
    private Cadete CadeteAsignado;
    private Estado estado;




    [JsonConstructor]

    public Pedidos(int nro, string obs, Cliente cliente, Estado estado)
    {
        this.Numero = nro;
        this.Obs = obs;
        this.cliente = cliente;
        this.Estado = estado;
        this.CadeteAsignado = new Cadete();

    }

    public Pedidos(string obs, Cliente cliente, Cadete cadete)
    {
        Nro = ++contadorPedidos;
        estado = Estado.PENDIENTE;
        this.CadeteAsignado = cadete;
        this.Obs = obs;
        this.cliente = cliente;

    }


    [JsonPropertyName("Numero")]
    public int Numero { get => Nro; set => Nro = value; }
    [JsonPropertyName("Obeservaciones")]
    public string Obeservaciones { get => Obs; set => Obs=value; }
    [JsonPropertyName("Estado")]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Estado Estado { get => estado; set => estado = value; }
    [JsonPropertyName("DatosCliente")]
    public Cliente Cliente { get => cliente; set => cliente = value; }
    [JsonPropertyName("datos_cadetes")]
    public Cadete Cadete { get => CadeteAsignado; set => CadeteAsignado = value; }

    public string VerDatosCliente()
    {
        return $"*** CLIENTE ASOCIADO AL PEDIDO NRO. {Nro} *** \n{cliente}";
    }

    public string VerDireccionCliente()
    {
        return $"Pedido NRO. {Nro} - Dirección del cliente: {cliente.Direccion}";
    }

    public override string ToString()
    {
        return $"PEDIDO NRO. {Nro} - Obs.: {Obs} - Cliente: {cliente.Nombre} - Cadete asignado: {(CadeteAsignado == null ? "NINGUNO" : Cadete.nombre)} - Estado: {estado}";
    }
}
