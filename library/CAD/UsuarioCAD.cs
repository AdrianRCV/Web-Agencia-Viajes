using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using library.EN;

namespace library.CAD
{
    public class UsuarioCAD
    {
        private string sCon = System.Configuration.ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        private string constring;

        public UsuarioCAD()
        {
            constring = ConfigurationManager.ConnectionStrings["AgenciaViajesBD"].ConnectionString;
        }

        //Este método convierte el texto plano en un código irreversible de 64 caracteres
        private string EncriptarContrasena(string constrasena)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(constrasena));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public bool create(UsuarioEN en)
        {
            bool ok = false;
            SqlConnection c = new SqlConnection(constring);
            try
            {
                c.Open();
                string passHaseada = EncriptarContrasena(en.Password);
                SqlCommand cmd = new SqlCommand("INSERT INTO Usuario (Nombre, Apellidos, Email, Password) VALUES (@n, @a, @e, @p)", c);
                cmd.Parameters.AddWithValue("@n", en.Nombre);
                cmd.Parameters.AddWithValue("@a", en.Apellidos);
                cmd.Parameters.AddWithValue("@e", en.Email);
                cmd.Parameters.AddWithValue("@p", passHaseada);
                if (cmd.ExecuteNonQuery() > 0) ok = true;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                if (c != null) c.Close();
            }
            return ok;
        }

        public bool readByEmail(UsuarioEN en)
        {
            bool ok = false;
            SqlConnection c = new SqlConnection(constring);
            try
            {
                c.Open();
                string passHaseada = EncriptarContrasena(en.Password);
                SqlCommand cmd = new SqlCommand("SELECT * FROM Usuario WHERE Email=@e", c);
                cmd.Parameters.AddWithValue("@e", en.Email);
                cmd.Parameters.AddWithValue("@p", passHaseada);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    ok = true;
                    en.Nombre = dr["Nombre"].ToString();
                    en.Apellidos = dr["Apellidos"].ToString();
                    en.Rol = Convert.ToInt32(dr["Rol"]);
                }
                dr.Close();
            }
            catch (SqlException ex) { throw ex; }
            finally { if (c != null) c.Close(); }
            return ok;
        }

        public int LoginORegistroGoogle(string email, string nombre, string apellidos, string googleId)
        {
            using (SqlConnection con = new SqlConnection(sCon))
            {
                con.Open();

                string queryBusqueda = "SELECT IdUsuario FROM Usuario WHERE GoogleId = @gid OR Email = @email";
                SqlCommand cmdBusqueda = new SqlCommand(queryBusqueda, con);
                cmdBusqueda.Parameters.AddWithValue("@gid", (object)googleId ?? DBNull.Value);
                cmdBusqueda.Parameters.AddWithValue("@email", email);

                object result = cmdBusqueda.ExecuteScalar();

                if (result != null)
                {
                    int idExistente = Convert.ToInt32(result);
                    string queryUpdate = "UPDATE Usuario SET GoogleId = @gid WHERE IdUsuario = @id";
                    SqlCommand cmdUpdate = new SqlCommand(queryUpdate, con);
                    cmdUpdate.Parameters.AddWithValue("@gid", googleId);
                    cmdUpdate.Parameters.AddWithValue("@id", idExistente);
                    cmdUpdate.ExecuteNonQuery();

                    return idExistente;
                }
                else
                {
                    string queryInsert = @"INSERT INTO Usuario (Nombre, Apellidos, Email, Password, Rol, GoogleId) 
                                           VALUES (@nom, @ape, @email, @pass, @rol, @gid);
                                           SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdInsert = new SqlCommand(queryInsert, con);
                    cmdInsert.Parameters.AddWithValue("@nom", nombre);
                    cmdInsert.Parameters.AddWithValue("@ape", apellidos);
                    cmdInsert.Parameters.AddWithValue("@email", email);
                    cmdInsert.Parameters.AddWithValue("@pass", Guid.NewGuid().ToString());
                    cmdInsert.Parameters.AddWithValue("@rol", 0);
                    cmdInsert.Parameters.AddWithValue("@gid", googleId);

                    return Convert.ToInt32(cmdInsert.ExecuteScalar());
                }
            }
        }

        public bool readPorId(UsuarioEN en)
        {
            bool ok = false;
            using (SqlConnection con = new SqlConnection(sCon))
            {
                string query = "SELECT * FROM Usuario WHERE IdUsuario = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", en.IdUsuario);
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        en.Nombre = dr["Nombre"].ToString();
                        en.Apellidos = dr["Apellidos"].ToString();
                        en.Email = dr["Email"].ToString();
                        en.Rol = Convert.ToInt32(dr["Rol"]);
                        ok = true;
                    }
                }
            }
            return ok;
        }

        public bool read(UsuarioEN en)
        {
            bool ok = false;
            SqlConnection c = new SqlConnection(constring);
            try
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Usuario WHERE Email = @e AND Password = @p", c);
                cmd.Parameters.AddWithValue("@e", en.Email);
                cmd.Parameters.AddWithValue("@p", en.Password);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    ok = true;
                    en.IdUsuario = Convert.ToInt32(dr["IdUsuario"]);
                    en.Nombre = dr["Nombre"].ToString();
                    en.Apellidos = dr["Apellidos"].ToString();
                    en.Rol = Convert.ToInt32(dr["Rol"]);
                }
                dr.Close();
            }
            catch (SqlException ex)
            {
                System.Diagnostics.Debug.WriteLine("Error SQL: " + ex.Message);
                throw new Exception("Error en BD: " + ex.Message);
            }
            finally
            {
                if (c != null) c.Close();
            }
            return ok;
        }

        public bool update(UsuarioEN en)
        {
            bool ok = false;
            SqlConnection c = new SqlConnection(constring);
            try
            {
                c.Open();
                string passHaseada = EncriptarContrasena(en.Password);
                SqlCommand cmd = new SqlCommand("UPDATE Usuario SET Nombre=@n, Apellidos=@a, Password=@p, Rol=@r WHERE Email=@e", c);
                cmd.Parameters.AddWithValue("@n", en.Nombre);
                cmd.Parameters.AddWithValue("@a", en.Apellidos);
                cmd.Parameters.AddWithValue("@p", passHaseada);
                cmd.Parameters.AddWithValue("@r", en.Rol);
                cmd.Parameters.AddWithValue("@e", en.Email);

                if (cmd.ExecuteNonQuery() > 0) ok = true;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                if (c != null) c.Close();
            }
            return ok;
        }

        public void delete(UsuarioEN en)
        {
            SqlConnection c = new SqlConnection(constring);
            try
            {
                c.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Usuario WHERE Email=@e", c);
                cmd.Parameters.AddWithValue("@e", en.Email);
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                if (c != null) c.Close();
            }
        }

        public DataSet readAll()
        {
            DataSet ds = new DataSet();
            try
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Usuario", constring);
                da.Fill(ds, "Usuario");
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            return ds;
        }
    }
}