using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace library.CAD
{
    // CAD (Capa de Acceso a Datos) para la entidad Favorito
    internal class FavoritoCAD
    {
        private string connectionString;

        public FavoritoCAD()
        {
            this.connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString();
        }


        /*
         * Métodos CRUD para la entidad Favorito
         */

        // Crea un nuevo favorito en la base de datos
        public bool Create(EN.FavoritoEN favorito)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand("INSERT INTO Favoritos (FechaAgregado, IdUsuario, IdBillete) VALUES (@FechaAgregado, @IdUsuario, @IdBillete)", connection);
                    command.Parameters.AddWithValue("@FechaAgregado", favorito.FechaAgregado);
                    command.Parameters.AddWithValue("@IdUsuario", favorito.IdUsuario);
                    command.Parameters.AddWithValue("@IdBillete", favorito.IdBillete);
                    return command.ExecuteNonQuery() != 0;
                    
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al crear el favorito: " + ex.Message);
            }
        }

        // Lee un favorito de la base de datos por su ID
        public bool Read(EN.FavoritoEN favorito)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new System.Data.SqlClient.SqlCommand("SELECT * FROM Favoritos WHERE Id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", favorito.Id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            favorito.FechaAgregado = reader.GetDateTime(reader.GetOrdinal("FechaAgregado"));
                            favorito.IdUsuario = reader.GetInt32(reader.GetOrdinal("IdUsuario"));
                            favorito.IdBillete = reader.GetInt32(reader.GetOrdinal("IdBillete"));
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error al leer el favorito: " + ex.Message);
            }
        }

        // Actualiza un favorito existente en la base de datos
        public bool Update(EN.FavoritoEN favorito)
        {
            try 
            { 
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new System.Data.SqlClient.SqlCommand("UPDATE Favoritos SET FechaAgregado = @FechaAgregado, IdUsuario = @IdUsuario, IdBillete = @IdBillete WHERE Id = @Id", connection);
                    command.Parameters.AddWithValue("@FechaAgregado", favorito.FechaAgregado);
                    command.Parameters.AddWithValue("@IdUsuario", favorito.IdUsuario);
                    command.Parameters.AddWithValue("@IdBillete", favorito.IdBillete);
                    command.Parameters.AddWithValue("@Id", favorito.Id);
                    return command.ExecuteNonQuery() != 0;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar el favorito: " + ex.Message);
            }
        }

        // Elimina un favorito de la base de datos por su ID
        public bool Delete(EN.FavoritoEN favorito)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new System.Data.SqlClient.SqlCommand("DELETE FROM Favoritos WHERE Id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", favorito.Id);
                    return command.ExecuteNonQuery() != 0;
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar el favorito: " + ex.Message);
            }
        }
    }
}
