using System;

namespace library.EN
{
    public class RutaEN
    {
        private int id_ruta;
        private string origen;
        private string destino;

        public int Id_ruta
        {
            get => id_ruta;
            set => id_ruta = value;
        }

        public string Origen
        {
            get => origen;
            set => origen = value;
        }

        public string Destino
        {
            get => destino;
            set => destino = value;
        }

        public RutaEN()
        {
            id_ruta = 0;
            origen = "";
            destino = "";
        }

        public RutaEN(int id, string origen, string destino)
        {
            this.id_ruta = id;
            this.origen = origen;
            this.destino = destino;
        }

        public bool create()
        {
            CAD.RutaCAD cad = new CAD.RutaCAD();
            return cad.Create(this);
        }

        public bool read()
        {
            CAD.RutaCAD cad = new CAD.RutaCAD();
            return cad.Read(this);
        }

        public bool update()
        {
            CAD.RutaCAD cad = new CAD.RutaCAD();
            return cad.Update(this);
        }

        public bool delete()
        {
            CAD.RutaCAD cad = new CAD.RutaCAD();
            return cad.Delete(this);
        }
    }
}