using CapaEntidad;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class ProductoDatos
    {
        public List<Producto> Listar()
        {
            List<Producto> lista = new List<Producto>();

            using (SqlConnection con = new SqlConnection(Conexion.cadena))
            {
                con.Open();

                string query = "SELECT * FROM Producto";

                SqlCommand cmd = new SqlCommand(query, con);

                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Producto()
                    {
                        IdProducto = (int)dr["IdProducto"],
                        NombreProducto = dr["NombreProducto"].ToString(),
                        Descripcion = dr["Descripcion"].ToString(),
                        Precio = (decimal)dr["Precio"],
                        Stock = (int)dr["Stock"],
                        ImagenURL = dr["ImagenURL"].ToString(),
                        Estado = (bool)dr["Estado"],
                        IdCategoria = (int)dr["IdCategoria"]
                    });
                }
            }

            return lista;
        }
    }
}