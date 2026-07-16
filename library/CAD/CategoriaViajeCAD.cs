using System;
using System.Configuration;
using System.Data.SqlClient;
using library.EN;

namespace library.CAD
{
    public class CategoriaViajeCAD
    {
        private string constring;

        public CategoriaViajeCAD()
        {
            constring = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        public bool Create(CategoriaViajeEN c)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"INSERT INTO CategoriaViaje (Nombre)
                                 VALUES (@nombre);";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    c.Id_categoria = Convert.ToInt32(result);
                    ok = true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Create CategoriaViaje: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        public bool Read(CategoriaViajeEN c)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"SELECT Nombre 
                                 FROM CategoriaViaje
                                 WHERE IdCategoria = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", c.Id_categoria);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    c.Nombre = reader["Nombre"].ToString();
                    ok = true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Read CategoriaViaje: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        public bool Update(CategoriaViajeEN c)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"UPDATE CategoriaViaje
                                 SET Nombre = @nombre
                                 WHERE IdCategoria = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@id", c.Id_categoria);

                con.Open();
                ok = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Update CategoriaViaje: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        public bool Delete(CategoriaViajeEN c)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"DELETE FROM CategoriaViaje
                                 WHERE IdCategoria = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", c.Id_categoria);

                con.Open();
                ok = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Delete CategoriaViaje: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }
    }
}