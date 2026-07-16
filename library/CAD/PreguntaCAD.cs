using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data; // Necesario para DataSet y DataTable
using System.Data.SqlClient;
using library.EN;

namespace library.CAD
{
    public class PreguntaCAD
    {
        private readonly string connectionString;

        public PreguntaCAD()
        {
            this.connectionString = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        // Módulo de lectura usando ACCESO DESCONECTADO (DataSet)
        public List<PreguntaEN> ReadPreguntas()
        {
            List<PreguntaEN> listaPreguntas = new List<PreguntaEN>();
            DataSet ds = new DataSet();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                
                string query = "SELECT idPregunta, Pregunta, Respuesta FROM Preguntas";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);

                try
                {
                    // Descarga desconectada de datos
                    adapter.Fill(ds, "Preguntas");
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Error al leer preguntas (Modo Desconectado): " + ex.Message);
                    return null;
                }
            }

            DataTable tabla = ds.Tables["Preguntas"];
            foreach (DataRow fila in tabla.Rows)
            {
                PreguntaEN en = new PreguntaEN
                {
                    // AJUSTADO: Mapeo con el nombre exacto de la columna 'idPregunta'
                    Id = Convert.ToInt32(fila["idPregunta"]),
                    Pregunta = fila["Pregunta"].ToString(),
                    Respuesta = fila["Respuesta"].ToString()
                };
                listaPreguntas.Add(en);
            }

            return listaPreguntas;
        }

        public bool CreatePregunta(PreguntaEN pregunta)
        {
            // La inserción sigue siendo una operación de acceso conectado, ya que necesitamos ejecutar un comando SQL directamente en la base de datos.
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO Pregunta (Pregunta, Respuesta) 
                                 VALUES (@Pregunta, @Respuesta)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Pregunta", pregunta.Pregunta);
                cmd.Parameters.AddWithValue("@Respuesta", pregunta.Respuesta);
                try
                {
                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("Error al insertar: " + ex.Message);
                    return false;
                }
            }
        }
    }
}