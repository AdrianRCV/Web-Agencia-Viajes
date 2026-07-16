using library.CAD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    public class UsuarioEN
    {
        private int idUsuario;
        private string nombre;
        private string apellidos;
        private string email;
        private string password;
        private int rol;

        public int IdUsuario { get => idUsuario; set => idUsuario = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Apellidos { get => apellidos; set => apellidos = value; }
        public string Email { get => email; set => email = value; }
        public string Password { get => password; set => password = value; }
        public int Rol { get => rol; set => rol = value; }

        public UsuarioEN() { }

        public UsuarioEN(string nombre, string apellidos, string email, string password, int rol = 0)
        {
            this.nombre = nombre;
            this.apellidos = apellidos;
            this.email = email;
            this.password = password;
            this.rol = rol;
        }

        public bool create()
        {
            UsuarioCAD uc = new UsuarioCAD();
            return uc.create(this);
        }

        public bool read()
        {
            UsuarioCAD uc = new UsuarioCAD();
            return uc.read(this);
        }

        public bool readByEmail()
        {
            UsuarioCAD cad = new UsuarioCAD();
            return cad.readByEmail(this);
        }

        public bool readPorId()
        {
            UsuarioCAD cad = new UsuarioCAD();
            return cad.readPorId(this);
        }

        public bool update()
        {
            UsuarioCAD cad = new UsuarioCAD();
            return cad.update(this);
        }

        public void delete()
        {
            UsuarioCAD uc = new UsuarioCAD();
            uc.delete(this);
        }
    }
}