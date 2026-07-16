using System;
using System.Configuration;
using System.Data.SqlClient;
using library.EN;

namespace library.CAD
{
    // Clase de acceso a datos para la entidad Agencia
    // Gestiona las operaciones CRUD contra la tabla Agencia de la BD
    public class AgenciaCAD
    {
        private string constring;

        public AgenciaCAD()
        {
            // Obtiene la cadena de conexión definida en Web.config
            constring = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        // Inserta una nueva agencia en la BD y asigna el ID generado al objeto
        public bool Create(AgenciaEN a)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"INSERT INTO Agencia (Nombre)
                                 VALUES (@nombre);";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", a.Nombre);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    a.Id_agencia = Convert.ToInt32(result);
                    ok = true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Create Agencia: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        // Busca una agencia por su ID y rellena el EN con su nombre
        public bool Read(AgenciaEN a)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"SELECT Nombre 
                                 FROM Agencia
                                 WHERE IdAgencia = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", a.Id_agencia);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    a.Nombre = reader["Nombre"].ToString();
                    ok = true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Read Agencia: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        // Actualiza el nombre de una agencia existente en la BD
        public bool Update(AgenciaEN a)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"UPDATE Agencia
                                 SET Nombre = @nombre
                                 WHERE IdAgencia = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", a.Nombre);
                cmd.Parameters.AddWithValue("@id", a.Id_agencia);

                con.Open();
                ok = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Update Agencia: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        // Elimina una agencia de la BD por su ID
        public bool Delete(AgenciaEN a)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"DELETE FROM Agencia
                                 WHERE IdAgencia = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", a.Id_agencia);

                con.Open();
                ok = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Delete Agencia: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }
    }
}