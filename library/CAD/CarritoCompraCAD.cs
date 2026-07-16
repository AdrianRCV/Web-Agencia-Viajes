using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using library.EN;

namespace library.CAD
{
    // Clase de acceso a datos para el carrito de compra
    // Gestiona las operaciones CRUD contra la tabla Carrito de la BD
    public class CarritoCompraCAD
    {
        private string constring;

        public CarritoCompraCAD()
        {
            // Obtiene la cadena de conexión definida en Web.config
            constring = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        // Crea un nuevo carrito para el usuario y devuelve su ID generado
        public bool Create(CarritoCompraEN en)
        {
            using (SqlConnection conn = new SqlConnection(constring))
            {
                string sql = "INSERT INTO Carrito (IdUsuario) VALUES (@uid); SELECT SCOPE_IDENTITY();";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", en.UsuarioId);
                conn.Open();
                en.IdCarrito = Convert.ToInt32(cmd.ExecuteScalar());
                return true;
            }
        }

        // Busca el carrito del usuario en la BD y rellena el EN con su IdCarrito
        public bool Read(CarritoCompraEN en)
        {
            using (SqlConnection conn = new SqlConnection(constring))
            {
                string sql = "SELECT * FROM Carrito WHERE IdUsuario = @uid";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", en.UsuarioId);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    en.IdCarrito = Convert.ToInt32(dr["IdCarrito"]);
                    return true;
                }
                return false;
            }
        }

        public bool Update(CarritoCompraEN en)
        {
            return true;
        }

        // Elimina todos los billetes del carrito del usuario
        public bool Delete(CarritoCompraEN en)
        {
            VaciarCarrito(en.UsuarioId);
            return true;
        }

        // Obtiene todos los billetes del carrito del usuario con sus datos completos
        // Hace JOIN con Billete, Ruta y Transporte para mostrar la información en pantalla
        public DataTable ObtenerCarritoUsuario(int idUsuario)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(constring))
            {
                string sql = @"SELECT B.IdBillete, B.PrecioBase, B.FechaViaje, 
                                      R.Origen, R.Destino, T.Tipo as TipoTransporte
                               FROM Carrito C
                               INNER JOIN Billete B ON C.IdBillete = B.IdBillete
                               INNER JOIN Ruta R ON B.IdRuta = R.IdRuta
                               INNER JOIN Transporte T ON B.IdTransporte = T.IdTransporte
                               WHERE C.IdUsuario = @uid";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", idUsuario);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Añade un billete al carrito del usuario si no estaba ya
        public void InsertarEnCarrito(int idUsuario, int idBillete)
        {
            using (SqlConnection conn = new SqlConnection(constring))
            {
                string sql = @"IF NOT EXISTS (SELECT 1 FROM Carrito WHERE IdUsuario = @uid AND IdBillete = @bid)
                               INSERT INTO Carrito (IdUsuario, IdBillete) VALUES (@uid, @bid)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", idUsuario);
                cmd.Parameters.AddWithValue("@bid", idBillete);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Elimina un billete concreto del carrito del usuario
        public void EliminarDelCarrito(int idUsuario, int idBillete)
        {
            using (SqlConnection conn = new SqlConnection(constring))
            {
                string sql = "DELETE FROM Carrito WHERE IdUsuario = @uid AND IdBillete = @bid";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", idUsuario);
                cmd.Parameters.AddWithValue("@bid", idBillete);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Elimina todos los billetes del carrito de un usuario
        public void VaciarCarrito(int idUsuario)
        {
            using (SqlConnection conn = new SqlConnection(constring))
            {
                string sql = "DELETE FROM Carrito WHERE IdUsuario = @uid";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", idUsuario);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}