using System;

namespace library.EN
{
    public class CategoriaViajeEN
    {
        private int id_categoria;
        private string nombre;

        public int Id_categoria
        {
            get => id_categoria;
            set => id_categoria = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }

        // Constructor vacío
        public CategoriaViajeEN()
        {
            id_categoria = 0;
            nombre = "";
        }

        // Constructor con parámetros
        public CategoriaViajeEN(int id_categoria, string nombre)
        {
            this.id_categoria = id_categoria;
            this.nombre = nombre;
        }

        // CRUD

        public bool create()
        {
            CAD.CategoriaViajeCAD cad = new CAD.CategoriaViajeCAD();
            return cad.Create(this);
        }

        public bool read()
        {
            CAD.CategoriaViajeCAD cad = new CAD.CategoriaViajeCAD();
            return cad.Read(this);
        }

        public bool update()
        {
            CAD.CategoriaViajeCAD cad = new CAD.CategoriaViajeCAD();
            return cad.Update(this);
        }

        public bool delete()
        {
            CAD.CategoriaViajeCAD cad = new CAD.CategoriaViajeCAD();
            return cad.Delete(this);
        }
    }
}