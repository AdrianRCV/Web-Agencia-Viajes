using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    // Clase OfertaEN que representa una oferta en el sistema
    internal class OfertaEN
    {
        // Atributos de la clase OfertaEN, correspondientes a las columnas de la tabla Oferta en la base de datos
        private int id;
        private DateTime fecha_fin;
        private float descuento;

        // Propiedades para acceder a los atributos de la clase OfertaEN
        public int Id { get => id; set => id = value; }
        public DateTime Fecha_fin { get => fecha_fin; set => fecha_fin = value; }
        public float Descuento { get => descuento; set => descuento = value; }

        //Metodos CRUD para la clase OfertaEN, que utilizan la clase OfertaCAD para interactuar con la base de datos
        public bool create()
        {
            CAD.OfertaCAD ofertaCAD = new CAD.OfertaCAD();
            return ofertaCAD.Create(this);
        }

        public bool read()
        {
            CAD.OfertaCAD ofertaCAD = new CAD.OfertaCAD();
            return ofertaCAD.Read(this);
        }

        public bool update()
        {
            CAD.OfertaCAD ofertaCAD = new CAD.OfertaCAD();
            return ofertaCAD.Update(this);
        }

        public bool delete()
        {
            CAD.OfertaCAD ofertaCAD = new CAD.OfertaCAD();
            return ofertaCAD.Delete(this);
        }
    }
}
