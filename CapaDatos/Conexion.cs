using CapaEntidad;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace CapaDatos
{
    internal class Conexion
    {
        public static string cadena = "Server=JHONADY\\SQLEXPRESS;Database=BDCoraMarket;Integrated Security=True;TrustServerCertificate=True;";

    }
    public class DatosProducto
    {
        public List<Producto> ListarProductos()
        {
            var lista = new List<Producto>();
            using var con = new SqlConnection(Conexion.cadena);
            using var cmd = new SqlCommand(@"
                SELECT p.IdProducto, p.NombreProducto, p.Descripcion,
                       p.Precio, p.Stock, p.ImagenURL, c.NombreCategoria
                FROM Producto p
                INNER JOIN Categoria c ON p.IdCategoria = c.IdCategoria
                WHERE p.Estado = 1", con);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Producto
                {
                    IdProducto = (int)dr["IdProducto"],
                    NombreProducto = dr["NombreProducto"].ToString(),
                    Descripcion = dr["Descripcion"].ToString(),
                    Precio = (decimal)dr["Precio"],
                    Stock = (int)dr["Stock"],
                    ImagenURL = dr["ImagenURL"].ToString(),
                    NombreCategoria = dr["NombreCategoria"].ToString()
                });
            }
            return lista;
        }
    }

    public class DatosCarrito
    {
        public bool AgregarAlCarrito(int idCliente, int idProducto, int cantidad)
        {
            using var con = new SqlConnection(Conexion.cadena);
            // Si ya existe ese producto en el carrito, suma la cantidad
            using var cmd = new SqlCommand(@"
                IF EXISTS (SELECT 1 FROM Carrito WHERE IdCliente=@ic AND IdProducto=@ip)
                    UPDATE Carrito SET Cantidad = Cantidad + @cant
                    WHERE IdCliente=@ic AND IdProducto=@ip
                ELSE
                    INSERT INTO Carrito (IdCliente, IdProducto, Cantidad)
                    VALUES (@ic, @ip, @cant)", con);
            cmd.Parameters.AddWithValue("@ic", idCliente);
            cmd.Parameters.AddWithValue("@ip", idProducto);
            cmd.Parameters.AddWithValue("@cant", cantidad);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }

        public List<Carrito> ObtenerCarrito(int idCliente)
        {
            var lista = new List<Carrito>();
            using var con = new SqlConnection(Conexion.cadena);
            using var cmd = new SqlCommand(@"
                SELECT c.IdCarrito, c.IdProducto, c.Cantidad,
                       p.NombreProducto, p.Precio
                FROM Carrito c
                INNER JOIN Producto p ON c.IdProducto = p.IdProducto
                WHERE c.IdCliente = @ic", con);
            cmd.Parameters.AddWithValue("@ic", idCliente);
            con.Open();
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                lista.Add(new Carrito
                {
                    IdCarrito = (int)dr["IdCarrito"],
                    IdProducto = (int)dr["IdProducto"],
                    Cantidad = (int)dr["Cantidad"],
                    NombreProducto = dr["NombreProducto"].ToString(),
                    Precio = (decimal)dr["Precio"],
                    IdCliente = idCliente
                });
            }
            return lista;
        }

        public bool EliminarDelCarrito(int idCarrito)
        {
            using var con = new SqlConnection(Conexion.cadena);
            using var cmd = new SqlCommand("DELETE FROM Carrito WHERE IdCarrito=@id", con);
            cmd.Parameters.AddWithValue("@id", idCarrito);
            con.Open();
            return cmd.ExecuteNonQuery() > 0;
        }
    }

    public class DatosPedido
    {
        public bool RealizarPedido(int idCliente, List<Carrito> items)
        {
            using var con = new SqlConnection(Conexion.cadena);
            con.Open();
            using var trans = con.BeginTransaction(); // Todo o nada
            try
            {
                decimal total = 0;
                foreach (var item in items)
                    total += item.Subtotal;

                // 1. Insertar cabecera del pedido y obtener su ID
                var cmdPedido = new SqlCommand(@"
                    INSERT INTO Pedido (IdCliente, Total, Estado)
                    VALUES (@ic, @total, 'Confirmado');
                    SELECT SCOPE_IDENTITY();", con, trans);
                cmdPedido.Parameters.AddWithValue("@ic", idCliente);
                cmdPedido.Parameters.AddWithValue("@total", total);
                int idPedido = Convert.ToInt32(cmdPedido.ExecuteScalar());

                // 2. Insertar cada línea de detalle y descontar stock
                foreach (var item in items)
                {
                    var cmdDetalle = new SqlCommand(@"
                        INSERT INTO DetallePedido (IdPedido, IdProducto, Cantidad, PrecioUnitario)
                        VALUES (@idp, @idprod, @cant, @precio);
                        UPDATE Producto SET Stock = Stock - @cant WHERE IdProducto = @idprod;",
                        con, trans);
                    cmdDetalle.Parameters.AddWithValue("@idp", idPedido);
                    cmdDetalle.Parameters.AddWithValue("@idprod", item.IdProducto);
                    cmdDetalle.Parameters.AddWithValue("@cant", item.Cantidad);
                    cmdDetalle.Parameters.AddWithValue("@precio", item.Precio);
                    cmdDetalle.ExecuteNonQuery();
                }

                // 3. Vaciar el carrito del cliente
                var cmdCarrito = new SqlCommand(
                    "DELETE FROM Carrito WHERE IdCliente=@ic", con, trans);
                cmdCarrito.Parameters.AddWithValue("@ic", idCliente);
                cmdCarrito.ExecuteNonQuery();

                trans.Commit();
                return true;
            }
            catch
            {
                trans.Rollback(); // Si algo falla, se deshace TODO
                return false;
            }
        }
    }
}
