using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.SqlServer.Server;

namespace library.CAD
{
    //Clase de acceso a datos para la entidad Oferta
    internal class OfertaCAD
    {
        private string connectionString;

        public OfertaCAD()
        {
            this.connectionString = ConfigurationManager.ConnectionStrings["DatabaseConnection"].ToString();
        }
        /*
         * Métodos CRUD para la entidad Oferta
         */

        /*
         Método para crear una nueva oferta en la base de datos. 
        Recibe un objeto OfertaEN con los datos de la oferta a crear y devuelve un booleano indicando si la operación fue exitosa o no.
         */
        public bool Create(EN.OfertaEN oferta)
        {
            try
            {   // Insertar una nueva oferta en la base de datos
                using (var connection =new SqlConnection(connectionString))
                {
                   var command = new SqlCommand("INSERT INTO Oferta (Fecha_fin, Descuento) VALUES (@Fecha_fin, @Descuento)", connection);
                    connection.Open();
                    command.Parameters.AddWithValue("@Fecha_fin", oferta.Fecha_fin);
                    command.Parameters.AddWithValue("@Descuento", oferta.Descuento);
                    // Ejecutar el comando y verificar si se insertó correctamente
                    return command.ExecuteNonQuery() > 0;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al crear la oferta: " + ex.Message);
                return false;
            }
        }

        /*
         Metodo para eliminar una oferta de la base de datos.
        Obtiene un objeto OfertaEN con el Id de la oferta a eliminar y devuelve un booleano indicando si la operación fue exitosa o no.
        */
        public bool Delete(EN.OfertaEN oferta)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var command = new SqlCommand("DELETE FROM Oferta WHERE Id = @Id", connection);
                    connection.Open();
                    command.Parameters.AddWithValue("@Id", oferta.Id);
                    return command.ExecuteNonQuery() > 0;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al eliminar la oferta: " + ex.Message);
                return false;
            }
        }

        /*
        Metodo para actualizar los datos de una oferta en la base de datos.
        Se busca la oferta existente y se actualiza sus campos segun los datos del objeto OfertaEN recibido. Devuelve un booleano indicando si la operación fue exitosa o no. 
        */
        public bool Update(EN.OfertaEN oferta)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var command = new SqlCommand("UPDATE Oferta SET Fecha_fin = @Fecha_fin, Descuento = @Descuento WHERE Id = @Id", connection);
                    connection.Open();
                    command.Parameters.AddWithValue("@Id", oferta.Id);
                    command.Parameters.AddWithValue("@Fecha_fin", oferta.Fecha_fin);
                    command.Parameters.AddWithValue("@Descuento", oferta.Descuento);
                    return command.ExecuteNonQuery() > 0;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al actualizar la oferta: " + ex.Message);
                return false;
            }
        }

        /*
        Metodo para leer los datos de una oferta desde la base de datos. 
        */
        public bool Read(EN.OfertaEN oferta)
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    var command = new SqlCommand("SELECT Fecha_fin, Descuento FROM Oferta WHERE Id = @Id", connection);
                    connection.Open();
                    command.Parameters.AddWithValue("@Id", oferta.Id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            oferta.Fecha_fin = reader.GetDateTime(0);
                            oferta.Descuento = reader.GetFloat(1);
                            return true;
                        }
                        else
                        {
                            return false; // No se encontró la oferta
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Error al leer la oferta: " + ex.Message);
                return false;
            }
        }
    }
}
