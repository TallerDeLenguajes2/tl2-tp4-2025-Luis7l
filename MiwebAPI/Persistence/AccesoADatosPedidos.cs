using System.Text.Json;
using cadeteria.models;
using utils;

namespace persistencia
{
    public class AccesoADatosPedidos
    {
        public List<Pedidos> Obtener()
        {
            var ListadoPedidosjson = ArchivosUtil.LeerArchivo("resources/datoPedidos.json").FirstOrDefault();
            if (string.IsNullOrWhiteSpace(ListadoPedidosjson))
            {
                return new List<Pedidos>();
            }
            var cadetes = JsonSerializer.Deserialize<List<Pedidos>>(ListadoPedidosjson);
            if (cadetes == null)
            {
                return new List<Pedidos>();
            }
            return cadetes;
        }

        public void guardar(List<Pedidos> pedidos)
        {
            var datoPedidos = JsonSerializer.Serialize<List<Pedidos>>(pedidos, new JsonSerializerOptions() { WriteIndented = true });
            ArchivosUtil.EscribirArchivo("resources/datosPediso.json",datoPedidos);
        }
    }
}