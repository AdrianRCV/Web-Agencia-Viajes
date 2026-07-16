using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using library.EN;

namespace library.CAD
{
    public class RutaCAD
    {
        private string constring;

        public RutaCAD()
        {
            constring = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        public DataTable ListarRutas()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(constring);
            try
            {
                string query = "SELECT IdRuta, Origen, Destino FROM Ruta ORDER BY IdRuta DESC";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en ListarRutas: " + ex.Message);
            }
            return dt;
        }

        public bool Create(RutaEN r)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"INSERT INTO Ruta (Origen, Destino)
                                 VALUES (@origen, @destino);
                                 SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@origen", r.Origen);
                cmd.Parameters.AddWithValue("@destino", r.Destino);

                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && result != DBNull.Value)
                {
                    r.Id_ruta = Convert.ToInt32(result);
                    ok = true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Create Ruta: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        public bool Read(RutaEN r)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"SELECT Origen, Destino
                                 FROM Ruta
                                 WHERE IdRuta = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", r.Id_ruta);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    r.Origen = reader["Origen"].ToString();
                    r.Destino = reader["Destino"].ToString();
                    ok = true;
                }
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Read Ruta: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        public bool Update(RutaEN r)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"UPDATE Ruta
                                 SET Origen = @origen,
                                     Destino = @destino
                                 WHERE IdRuta = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@origen", r.Origen);
                cmd.Parameters.AddWithValue("@destino", r.Destino);
                cmd.Parameters.AddWithValue("@id", r.Id_ruta);

                con.Open();
                ok = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Update Ruta: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }

        public bool Delete(RutaEN r)
        {
            bool ok = false;
            SqlConnection con = new SqlConnection(constring);

            try
            {
                string query = @"DELETE FROM Ruta
                                 WHERE IdRuta = @id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", r.Id_ruta);

                con.Open();
                ok = cmd.ExecuteNonQuery() > 0;
            }
            catch (SqlException ex)
            {
                Console.WriteLine("Error en Delete Ruta: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return ok;
        }
    }
}