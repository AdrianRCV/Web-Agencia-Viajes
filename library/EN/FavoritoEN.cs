using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    // EN (Entidad de Negocio) para la entidad Favorito
    internal class FavoritoEN
    {
        // Atributos de la clase FavoritoEN, correspondientes a las columnas de la tabla Favoritos en la base de datos
        private int id;
        private DateTime fecha_agregado;
        private int id_usuario;
        private int id_billete;

        // Propiedades públicas para acceder a los atributos privados
        public int Id { get { return id; } set { id = value; } }
        public DateTime FechaAgregado { get { return fecha_agregado; } set { fecha_agregado = value; } }
        public int IdUsuario { get { return id_usuario; } set { id_usuario = value; } }
        public int IdBillete { get { return id_billete; } set { id_billete = value; } }


        //Métodos CRUD (Create, Read, Update, Delete) que interactúan con la capa de acceso a datos (CAD) para realizar operaciones en la base de datos
        public void Create()
        {
            CAD.FavoritoCAD favoritoCAD = new CAD.FavoritoCAD();
            favoritoCAD.Create(this);
        }

        public void Read()
        {
            CAD.FavoritoCAD favoritoCAD = new CAD.FavoritoCAD();
            favoritoCAD.Read(this);
        }

        public void Update()
        {
            CAD.FavoritoCAD favoritoCAD = new CAD.FavoritoCAD();
            favoritoCAD.Update(this);
        }

        public void Delete()
        {
            CAD.FavoritoCAD favoritoCAD = new CAD.FavoritoCAD();
            favoritoCAD.Delete(this);
        }
    }
}
