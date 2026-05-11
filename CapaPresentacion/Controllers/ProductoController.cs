using Microsoft.AspNetCore.Mvc;
using CapaNegocio;

namespace CapaPresentacion.Controllers
{
    public class ProductoController : Controller
    {
        NegocioProducto negocio = new NegocioProducto();

        public IActionResult Index()
        {
            var lista = negocio.ListarProductos();

            return View(lista);
        }
    }
}