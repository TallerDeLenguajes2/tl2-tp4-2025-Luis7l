using System.IO.Compression;
using System.Text.Json.Serialization;


namespace cadeteria.models;

public class Cadeteria
{
    private const float PrecioPedido = 500;
    private string nombre;
    private string telefono;
    private List<Cadete> ListadoCadetes;
    private List<Pedidos> pedidosAsignados;
    private List<Pedidos> pedidosTomados;
    public Cadeteria()
    {
        nombre = string.Empty;
        telefono = string.Empty;
        pedidosAsignados = new List<Pedidos>();
        pedidosTomados = new List<Pedidos>();
        ListadoCadetes = new List<Cadete>();
    }
    public Cadeteria(string nombre, string telefono) : this()
    {
        this.nombre = nombre;
        this.telefono = telefono;

    }
    [JsonPropertyName("nombre")]
    public string Nombre { get => nombre; set => nombre = value; }
    [JsonPropertyName("telefono")]
    public string Telefono { get => telefono; set => telefono = value; }
    public List<Cadete> listadoCadetes { get => ListadoCadetes; set => ListadoCadetes = value; }
    public List<Pedidos> PedidosAsignados { get => pedidosAsignados; set => pedidosAsignados = value; }
    public List<Pedidos> PedidosTomados { get => pedidosTomados; set => pedidosTomados = value; }
    public void TomarPedido(Pedidos pedido)
    {
        PedidosTomados.Add(pedido);
    }

    public void AsignarCadete(Cadete cadete, Pedidos pedido)
    {
        pedido.Cadete = cadete;

        /*
        cadete.Pedidos.Add(pedido);

        // si el pedido le pertenecía a otro cliente, se lo remuevo
        var cadeteReasignado = listadoCadetes.Where(c => c.Id != cadete.Id && c.Pedidos.Contains(pedido)).FirstOrDefault();
        if (cadeteReasignado != null) cadeteReasignado.Pedidos.Remove(pedido);
        */

        // también remuevo el pedido de la lista de pedidos para que no se duplique
        PedidosTomados.Remove(pedido);
        PedidosAsignados.Add(pedido);
    }

    public void AltaCadete(Cadete cadete)
    {
        listadoCadetes.Add(cadete);
    }

    public List<Pedidos> ObtenerTodosLosPedidos()
    {
        return PedidosTomados.Concat(PedidosAsignados).ToList();
    }

    public float JornalACobrar(int idCadete)
    {
        return PrecioPedido * PedidosTomados.Where(p => p.Cadete.id == idCadete).Count();
    }

    public List<Pedidos> BuscarPedidos(int idCadete)
    {
        return PedidosAsignados.Where(p => p.Cadete.id == idCadete).ToList();
    }
    public Cadete? BuscarCadete(int idCadete)
    {
        return listadoCadetes.Where(c => c.id == idCadete).FirstOrDefault();
    }
    public Pedidos? BuscarPedidoTomado(int idPedido)
    {
        return pedidosTomados.Where(p => p.Numero == idPedido).FirstOrDefault();
    }
    public InformeCadeteria ObtenerInforme()
    {
        return new InformeCadeteria(this).Generar();
    }

    public override string ToString()
    {
        return $"CADETERIA: {nombre} - {telefono}";
    }
}






