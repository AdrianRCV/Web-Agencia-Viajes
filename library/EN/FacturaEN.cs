using System;
using System.Collections.Generic;
using library.CAD;

namespace library.EN
{
    public class FacturaEN
    {
        private int id;
        private DateTime fecha;
        private int usuarioID;
        private float total;

        public int Id { get { return id; } set { id = value; } }
        public DateTime Fecha { get { return fecha; } set { fecha = value; } }
        public int UsuarioID { get { return usuarioID; } set { usuarioID = value; } }
        public float Total { get { return total; } set { total = value; } }

        //Crea una instancia vacia de la factura
        public FacturaEN() { }

        //Método principal. Llama al Create del CAD, le pasa el objeto actual y actualiza el ID.
        public int CreateFactura()
        {
            FacturaCAD cad = new FacturaCAD();
            this.id = cad.Create(this);
            return this.id;
        }
    }
}