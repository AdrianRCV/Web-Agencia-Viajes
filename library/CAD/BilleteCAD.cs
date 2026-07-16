using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using library.EN;

namespace library.CAD
{
    /*
     * Clase de acceso a datos para la entidad Billete. 
     * Proporciona métodos para realizar operaciones CRUD, así como consultas específicas para buscar billetes, listar destacados y obtener detalles.
    */
    public class CADBIllete
    {
        private string connectionString;

        public CADBIllete()
        {
            connectionString = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        /*
        Metodo para buscar billetes según criterios de origen, destino, fecha y tipo de transporte. 
        */
        public DataTable BuscarBilletes(string origen, string destino, string fecha, string transporte)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT B.IdBillete, B.PrecioBase, B.FechaViaje, 
                               R.Origen, R.Destino, T.Tipo as TipoTransporte
                        FROM Billete B
                        INNER JOIN Ruta R ON B.IdRuta = R.IdRuta
                        INNER JOIN Transporte T ON B.IdTransporte = T.IdTransporte
                        WHERE R.Origen LIKE @ori 
                          AND R.Destino LIKE @des
                          AND B.IdBillete NOT IN (SELECT IdBillete FROM LineaFactura)";

                if (!string.IsNullOrEmpty(fecha)) sql += " AND CAST(B.FechaViaje AS DATE) = @fec";
                if (transporte != "todos") sql += " AND T.Tipo = @tra";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ori", "%" + origen + "%");
                cmd.Parameters.AddWithValue("@des", "%" + destino + "%");
                if (!string.IsNullOrEmpty(fecha)) cmd.Parameters.AddWithValue("@fec", fecha);
                if (transporte != "todos") cmd.Parameters.AddWithValue("@tra", transporte);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Metodo para listar los billetes más recientes que no han sido comprados, limitando la cantidad de resultados.
        public DataTable ListarDestacados(int cantidad)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT TOP (@limit) B.IdBillete, B.PrecioBase, B.FechaViaje, 
                               R.Origen, R.Destino, T.Tipo as TipoTransporte
                        FROM Billete B
                        INNER JOIN Ruta R ON B.IdRuta = R.IdRuta
                        INNER JOIN Transporte T ON B.IdTransporte = T.IdTransporte
                        WHERE B.IdBillete NOT IN (SELECT IdBillete FROM LineaFactura)
                        ORDER BY B.IdBillete DESC";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@limit", cantidad);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Metodo para obtener todos los billetes disponibles que no han sido comprados, mostrando información relevante como origen, destino y tipo de transporte.
        public DataTable ObtenerTodos()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT B.IdBillete, B.PrecioBase, B.FechaViaje, 
                               R.Origen, R.Destino, T.Tipo as TipoTransporte
                        FROM Billete B
                        INNER JOIN Ruta R ON B.IdRuta = R.IdRuta
                        INNER JOIN Transporte T ON B.IdTransporte = T.IdTransporte
                        WHERE B.IdBillete NOT IN (SELECT IdBillete FROM LineaFactura)";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        // Metodo para obtener el detalle completo de un billete específico, incluyendo información de la ruta, transporte y agencia asociada.
        public DataTable ObtenerDetalle(int id)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"SELECT B.*, R.Origen, R.Destino, T.Tipo as TipoTransporte, A.Nombre as NombreAgencia
                        FROM Billete B
                        INNER JOIN Ruta R ON B.IdRuta = R.IdRuta
                        INNER JOIN Transporte T ON B.IdTransporte = T.IdTransporte
                        INNER JOIN Agencia A ON B.IdAgencia = A.IdAgencia
                        WHERE B.IdBillete = @id";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        // Metodo para obtener una lista de rutas disponibles, mostrando el origen y destino concatenados para facilitar la selección en interfaces de usuario.
        public DataTable ObtenerRutas()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = "SELECT IdRuta, Origen + ' - ' + Destino as NombreRuta FROM Ruta";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.Fill(dt);
            }
            return dt;
        }

        //Metodo para obtener una lista de tipos de transporte disponibles, mostrando el tipo para facilitar la selección en interfaces de usuario.
        public DataTable ObtenerTransportes()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdTransporte, Tipo FROM Transporte", conn);
                da.Fill(dt);
            }
            return dt;
        }

        //Metodo para obtener una lista de agencias disponibles, mostrando el nombre para facilitar la selección en interfaces de usuario.
        public DataTable ObtenerAgencias()
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT IdAgencia, Nombre FROM Agencia", conn);
                da.Fill(dt);
            }
            return dt;
        }

        //Metodo para obtener todos los billetes asociados a un usuario específico, mostrando información relevante como fecha de viaje, precio, origen, destino y tipo de transporte.
        public DataTable ObtenerBilletesPorUsuario(int idUsuario)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT B.IdBillete, B.FechaViaje, B.PrecioBase, 
                                 R.Origen, R.Destino, T.Tipo as TipoTransporte, F.FechaEmision
                                 FROM Billete B
                                 INNER JOIN Ruta R ON B.IdRuta = R.IdRuta
                                 INNER JOIN Transporte T ON B.IdTransporte = T.IdTransporte
                                 INNER JOIN LineaFactura LF ON B.IdBillete = LF.IdBillete
                                 INNER JOIN Factura F ON LF.IdFactura = F.IdFactura
                                 WHERE F.IdUsuario = @u";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@u", idUsuario);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        //Metodo para insertar un nuevo billete en la base de datos, utilizando los datos proporcionados en un objeto BilleteEN.
        public bool InsertarNuevo(EN.BilleteEN en)
        {
            bool ok = false;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string sql = @"INSERT INTO Billete (IdAgencia, IdTransporte, IdRuta, IdCategoria, IdOferta, PrecioBase, FechaViaje) 
                               VALUES (@ag, @tr, @ru, @ca, @of, @pr, @fe)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@ag", en.Id_agencia);
                cmd.Parameters.AddWithValue("@tr", en.Id_transporte);
                cmd.Parameters.AddWithValue("@ru", en.Id_ruta);
                cmd.Parameters.AddWithValue("@ca", en.Id_categoria);
                cmd.Parameters.AddWithValue("@of", DBNull.Value);
                cmd.Parameters.AddWithValue("@pr", en.Precio_base);
                cmd.Parameters.AddWithValue("@fe", en.Fecha_viaje);
                conn.Open();
                if (cmd.ExecuteNonQuery() > 0) ok = true;
            }
            return ok;
        }

        //Metodo para eliminar un billete de la base de datos, asegurando que se eliminen también las referencias en el carrito de compras para mantener la integridad referencial.
        public bool Eliminar(int id)
        {
            bool ok = false;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string sqlCarrito = "DELETE FROM Carrito WHERE IdBillete = @id";
                SqlCommand cmdCarrito = new SqlCommand(sqlCarrito, conn);
                cmdCarrito.Parameters.AddWithValue("@id", id);
                cmdCarrito.ExecuteNonQuery();

                string sqlBillete = "DELETE FROM Billete WHERE IdBillete = @id";
                SqlCommand cmdBillete = new SqlCommand(sqlBillete, conn);
                cmdBillete.Parameters.AddWithValue("@id", id);

                if (cmdBillete.ExecuteNonQuery() > 0) ok = true;
            }
            return ok;
        }


        /*
        Metodos CRUD que implementan las operaciones de creación, lectura, actualización y eliminación de billetes utilizando los métodos específicos para cada operación, 
        asegurando la correcta manipulación de los datos en la base de datos. 
        */

        public bool Create(EN.BilleteEN billete)
        {
            return InsertarNuevo(billete);
        }

        public bool Read(EN.BilleteEN billete)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT * FROM Billete WHERE IdBillete = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", billete.ID_billete);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        billete.Id_agencia = Convert.ToInt32(reader["IdAgencia"]);
                        billete.Id_transporte = Convert.ToInt32(reader["IdTransporte"]);
                        billete.Id_ruta = Convert.ToInt32(reader["IdRuta"]);
                        billete.Id_categoria = Convert.ToInt32(reader["IdCategoria"]);
                        billete.Id_oferta = Convert.ToInt32(reader["IdOferta"]);
                        billete.Precio_base = Convert.ToSingle(reader["PrecioBase"]);
                        billete.Fecha_viaje = Convert.ToDateTime(reader["FechaViaje"]);
                        return true;
                    }
                }
            }
            return false;
        }

        public bool Update(EN.BilleteEN billete)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = @"UPDATE Billete SET IdAgencia = @ag, IdTransporte = @tr, 
                                 IdRuta = @ru, IdCategoria = @ca, IdOferta = @of, 
                                 PrecioBase = @pr, FechaViaje = @fe 
                                 WHERE IdBillete = @id";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@ag", billete.Id_agencia);
                cmd.Parameters.AddWithValue("@tr", billete.Id_transporte);
                cmd.Parameters.AddWithValue("@ru", billete.Id_ruta);
                cmd.Parameters.AddWithValue("@ca", billete.Id_categoria);
                cmd.Parameters.AddWithValue("@of", billete.Id_oferta);
                cmd.Parameters.AddWithValue("@pr", billete.Precio_base);
                cmd.Parameters.AddWithValue("@fe", billete.Fecha_viaje);
                cmd.Parameters.AddWithValue("@id", billete.ID_billete);

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(EN.BilleteEN billete)
        {
            return Eliminar(billete.ID_billete);
        }
    }
}