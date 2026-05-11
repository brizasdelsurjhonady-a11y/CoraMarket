using CapaDatos;
using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Text;

namespace CapaNegocio
{
    public class NegocioProducto
    {
        private readonly DatosProducto _dp = new DatosProducto();

        public List<Producto> ListarProductos() => _dp.ListarProductos();
    }

    public class NegocioCarrito
    {
        private readonly DatosCarrito _dc = new DatosCarrito();

        public bool AgregarAlCarrito(int idCliente, int idProducto, int cantidad)
        {
            if (cantidad <= 0) return false; // Validación básica
            return _dc.AgregarAlCarrito(idCliente, idProducto, cantidad);
        }

        public List<Carrito> ObtenerCarrito(int idCliente) =>
            _dc.ObtenerCarrito(idCliente);

        public bool EliminarDelCarrito(int idCarrito) =>
            _dc.EliminarDelCarrito(idCarrito);
    }

    public class NegocioPedido
    {
        private readonly DatosPedido _datosPedido = new DatosPedido();
        private readonly DatosCarrito _datosCarrito = new DatosCarrito();

        public (bool ok, string mensaje) RealizarPedido(int idCliente)
        {
            var items = _datosCarrito.ObtenerCarrito(idCliente);
            if (items.Count == 0)
                return (false, "El carrito está vacío.");

            bool resultado = _datosPedido.RealizarPedido(idCliente, items);
            return resultado
                ? (true, "¡Pedido realizado con éxito!")
                : (false, "Ocurrió un error al procesar el pedido.");
        }
    }
}
