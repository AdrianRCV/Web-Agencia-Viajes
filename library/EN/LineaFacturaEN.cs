using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Policy;
using library.CAD;

namespace library.EN
{
    internal class LineaFacturaEN
    {
        private int id;
        private int facturaId;
        private int billeteId;

        public int Id { get { return id; } set { id = value; } }
        public int FacturaId { get { return facturaId; } set { facturaId = value; } }
        public int BilleteId { get {return billeteId; } set { billeteId = value; } }

        //Permite la creación de objetos de linea
        public LineaFacturaEN()
        {

        }

        //Solicita al CAD la inserción de registro.
        public void CreateLinea()
        {
            LineaFacturaCAD cad = new LineaFacturaCAD();
            cad.Create(this);
        }

        //Llama al CAD para que haga su función
        public List<LineaFacturaEN> ReadByFactura(int facturaId)
        {
            LineaFacturaCAD cad = new LineaFacturaCAD();
            return cad.ReadByFactura(facturaId);
        }
    }
}
