using System;

namespace CapaEntidad
{
    public class Producto
    {
        public int IdProducto { get; set; }

        public string? NombreProducto { get; set; }

        public string? Descripcion { get; set; }

        public decimal Precio { get; set; }

        public int Stock { get; set; }

        public string? ImagenURL { get; set; }

        public string? NombreCategoria { get; set; }

        public bool Estado { get; set; }

        public int IdCategoria { get; set; }
    }

    public class Carrito
    {
        public int IdCarrito { get; set; }

        public int IdCliente { get; set; }

        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        public string? NombreProducto { get; set; }

        public decimal Precio { get; set; }

        public decimal Subtotal => Cantidad * Precio;
    }

    public class Pedido
    {
        public int IdPedido { get; set; }

        public int IdCliente { get; set; }

        public decimal Total { get; set; }

        public string? Estado { get; set; }
    }

    public class DetallePedido
    {
        public int IdProducto { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
    }
}