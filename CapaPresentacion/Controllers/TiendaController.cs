
using CapaNegocio;
using Microsoft.AspNetCore.Mvc;

namespace CapaPresentacion.Controllers
{
    public class TiendaController : Controller
    {
        private readonly NegocioProducto _negProducto = new NegocioProducto();
        private readonly NegocioCarrito _negCarrito = new NegocioCarrito();
        private readonly NegocioPedido _negPedido = new NegocioPedido();

        // Obtiene el IdCliente de la sesión (para esta demo usamos ID fijo = 1)
        private int IdCliente => 1;

        // GET: /Tienda
        public IActionResult Index()
        {
            var productos = _negProducto.ListarProductos();
            return View(productos);
        }

        // POST: /Tienda/AgregarCarrito
        [HttpPost]
        public IActionResult AgregarCarrito(int idProducto, int cantidad)
        {
            _negCarrito.AgregarAlCarrito(IdCliente, idProducto, cantidad);
            return RedirectToAction("Carrito");
        }

        // GET: /Tienda/Carrito
        public IActionResult Carrito()
        {
            var items = _negCarrito.ObtenerCarrito(IdCliente);
            return View(items);
        }

        // POST: /Tienda/Eliminar
        [HttpPost]
        public IActionResult Eliminar(int idCarrito)
        {
            _negCarrito.EliminarDelCarrito(idCarrito);
            return RedirectToAction("Carrito");
        }

        // POST: /Tienda/ConfirmarPedido
        [HttpPost]
        public IActionResult ConfirmarPedido()
        {
            var (ok, mensaje) = _negPedido.RealizarPedido(IdCliente);
            TempData["Mensaje"] = mensaje;
            TempData["Ok"] = ok;
            return RedirectToAction("Confirmacion");
        }

        // GET: /Tienda/Confirmacion
        public IActionResult Confirmacion()
        {
            return View();
        }
    }
}
