
using Microsoft.AspNetCore.Mvc;

using cadeteria.models;
namespace tl2_tp4_2025_Luis7L.Controllers;

[ApiController]
[Route("[Controller]")]

public class CadeteriaController : ControllerBase
{
    [HttpGet("GetPedidos")]
    public ActionResult<List<Pedidos>> GetPedidos()
    {

        if (Program.cadeteria == null)
        {
            return StatusCode(404, "La cadeteria no se a cargado correctamente");
        }
        return Ok(Program.cadeteria.ObtenerTodosLosPedidos());

    }
    [HttpGet("GetCadetes")]
    public ActionResult<List<Cadete>> GetCadetes()
    {
        if (Program.cadeteria == null)
        {
            return StatusCode(404, "La cadeteria no se a cargado correctamente");
        }
        return Ok(Program.cadeteria.listadoCadetes);
    }
    [HttpGet("GetInforme")]
    public ActionResult<List<InformeCadeteria>> GetCadeteria()
    {
        if (Program.cadeteria == null)
        {
            return StatusCode(404, "La cadeteria no se a cargado correctamente");
        }
        return Ok(Program.cadeteria.ObtenerInforme());
    }
    [HttpPost("AgregarPedido")]
    public IActionResult AgregarPedido([FromBody] Pedidos pedido)
    {
        if (Program.cadeteria == null)
        {
            return StatusCode(404, "La cadeteria no se cargo correctamente");
        }
        Program.cadeteria.TomarPedido(pedido);

        return Ok($"Datos del pedido [{pedido}]");
    }
    [HttpPut("AsignarPedido")]
    public IActionResult AsignarPedido(int idpedido, int idcadete)
    {
        if (Program.cadeteria == null)
        {
            return StatusCode(404, "La cadeteria no se cargo correctamente");
        }
        var cadete = Program.cadeteria.BuscarCadete(idcadete);
        if (cadete == null || cadete.id == -1)
        {
            return BadRequest($"No se encontro el cadete con el id:{idcadete} ");
        }
        var pedido = Program.cadeteria.BuscarPedidoTomado(idpedido);
        if (pedido == null)
        {
            return BadRequest($"No existe el pedido tomado con el id:{idpedido} ");
        }
        Program.cadeteria.AsignarCadete(cadete, pedido);
        return Ok($"Se asigno el pedido nro {idpedido} al cadete {cadete.nombre}");
    }
    [HttpPut("CambiarEstadoPedido")]
    public IActionResult CambiarEstadoPedido(int idpedido, int nuevoEstado)
    {
        if (Program.cadeteria == null)
        {
            return StatusCode(404, "La cadeteria no se cargo correctamente");
        }
        var pedido = Program.cadeteria.ObtenerTodosLosPedidos().Where(p => p.Numero == idpedido).FirstOrDefault();
        if (pedido == null)
        {
            return BadRequest($"No existe el pedido con el {idpedido}");
        }
        if (!Enum.IsDefined(typeof(Estado), nuevoEstado))
        {
            return BadRequest("No existe el estado ");
        }
        pedido.Estado = (Estado)nuevoEstado;
        return Ok($"Se cambio con existo el estado al pedido: {pedido.Numero}");
    }
    [HttpPut("CambiarCadetePedido")]
    public IActionResult CambiarCadetePedido(int idpedido, int idNcadete)
    {
        if (Program.cadeteria == null)
        {
            return StatusCode(404, "la cadeteria no se cargo correctamente");
        }
        var pedido = Program.cadeteria.ObtenerTodosLosPedidos().Where(p => p.Numero == idpedido).FirstOrDefault();
        if (pedido == null)
        {
            return BadRequest("No existe el pedido");
        }
        var cadete = Program.cadeteria.BuscarCadete(idNcadete);
        if (cadete == null || cadete.id == -1)
        {
            return BadRequest($"No existe el cadete con el id {idNcadete}");
        }
        pedido.Cadete = cadete;
        return Ok($"Se cambio de manera existosa el cadete del pedido {idpedido} al cadete {cadete.nombre}");
    }
}