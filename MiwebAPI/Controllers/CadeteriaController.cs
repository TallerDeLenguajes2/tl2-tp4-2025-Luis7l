
using Microsoft.AspNetCore.Mvc;
using persistencia;
using cadeteria.models;
using persistencia;
using Microsoft.VisualBasic;
namespace tl2_tp4_2025_Luis7L.Controllers;

[ApiController]
[Route("[Controller]")]

public class CadeteriaController : ControllerBase
{
    private Cadeteria cadeteria;
    private AccesoADatosCadeteria datosCadeteria;
    private AccesoADatosCadetes datosCadetes;
    private AccesoADatosPedidos datosPedidos;

    public CadeteriaController()
    {
        datosCadeteria = new AccesoADatosCadeteria();
        datosCadetes = new AccesoADatosCadetes();
        datosPedidos = new AccesoADatosPedidos();
        cadeteria = datosCadeteria.obtener();
        cadeteria.AgregarListaCadetes(datosCadetes.Obtener());
        cadeteria.AgregarListaPedidos(datosPedidos.Obtener());
    }
    [HttpGet("GetPedidos")]
    public ActionResult<List<Pedidos>> GetPedidos()
    {

        return Ok(cadeteria.ObtenerTodosLosPedidos());

    }
    [HttpGet("GetPedidosAsignados")]
    public ActionResult<List<Pedidos>> GetPedidosAsignados()
    {
        return Ok(cadeteria.PedidosAsignados);
    }
    [HttpGet("GetPedidosTomados")]
    public ActionResult<List<Pedidos>> GetPedidosTomados()
    {
        return Ok(cadeteria.PedidosTomados);
    }

    [HttpGet("GetCadetes")]
    public ActionResult<List<Cadete>> GetCadetes()
    {
        return Ok(cadeteria.listadoCadetes);
    }
    [HttpGet("GetInforme")]
    public ActionResult<List<InformeCadeteria>> GetCadeteria()
    {

        return Ok(cadeteria.ObtenerInforme());
    }
    [HttpPost("AgregarPedido")]
    public IActionResult AgregarPedido([FromBody] Pedidos pedido)
    {
        if (cadeteria.ExistePedido(pedido.Numero))
        {
            return BadRequest($"ya existe un pedido con el nro. {pedido.Numero}");
        }
        cadeteria.TomarPedido(pedido);
        datosPedidos.guardar(cadeteria.ObtenerTodosLosPedidos());
        return Ok($"Datos del pedido [{pedido}]");
    }
    [HttpPut("AsignarPedido")]
    public IActionResult AsignarPedido(int idpedido, int idcadete)
    {
       
        var cadete = cadeteria.BuscarCadete(idcadete);
        if (cadete == null || cadete.id == -1)
        {
            return BadRequest($"No se encontro el cadete con el id:{idcadete} ");
        }
        var pedido = cadeteria.BuscarPedidoTomado(idpedido);
        if (pedido == null)
        {
            return BadRequest($"No existe el pedido tomado con el id:{idpedido} ");
        }
        cadeteria.AsignarCadete(cadete, pedido);
        datosPedidos.guardar(cadeteria.ObtenerTodosLosPedidos());
        return Ok($"Se asigno el pedido nro {idpedido} al cadete {cadete.nombre}");
    }
    [HttpPut("CambiarEstadoPedido")]
    public IActionResult CambiarEstadoPedido(int idpedido, int nuevoEstado)
    {
        var pedido = cadeteria.ObtenerTodosLosPedidos().Where(p => p.Numero == idpedido).FirstOrDefault();
        
        
        if (pedido == null)
        {
            return BadRequest($"No existe el pedido con el {idpedido}");
        }
        if (!Enum.IsDefined(typeof(Estado), nuevoEstado))
        {
            return BadRequest("No existe el estado ");
        }
        pedido.Estado = (Estado)nuevoEstado;
        datosPedidos.guardar(cadeteria.ObtenerTodosLosPedidos());
        return Ok($"Se cambio con existo el estado al pedido: {pedido.Numero}");
    }
    [HttpPut("CambiarCadetePedido")]
    public IActionResult CambiarCadetePedido(int idpedido, int idNcadete)
    {
       
        var pedido = cadeteria.ObtenerTodosLosPedidos().Where(p => p.Numero == idpedido).FirstOrDefault();
        if (pedido == null)
        {
            return BadRequest("No existe el pedido");
        }
        var cadete = cadeteria.BuscarCadete(idNcadete);
        if (cadete == null || cadete.id == -1)
        {
            return BadRequest($"No existe el cadete con el id {idNcadete}");
        }
        pedido.Cadete = cadete;
        return Ok($"Se cambio de manera existosa el cadete del pedido {idpedido} al cadete {cadete.nombre}");
    }
}