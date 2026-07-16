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
    internal class ReclamacionesEN
    {
        private int id;
        private string descripcion;
        private string usuarioDNI;
        private int billeteId;

        public int Id { get { return id; }  set { id = value; } }
        public string Descripcion { get { return descripcion; } set { descripcion = value; } }
        public string UsuarioDNI { get { return usuarioDNI; } set { usuarioDNI = value; } }
        public int BilleteId { get { return billeteId; } set { billeteId = value; } }

        //Inicializa el objeto vacío
        public ReclamacionesEN() { }

        //Invoca al CAD para que ejecute su logica
        public void CreateReclamacion()
        {
            new ReclamacionesCAD().Create(this);
        }

        //Invoca al CAD para filtrar y recuperar una lista de reclamaciones que contengan una palabra específica.
        public List<ReclamacionesEN> SearchByWord(string word)
        {
            ReclamacionesCAD cad = new ReclamacionesCAD();
            return new ReclamacionesCAD().SearchByWord(word);
        }
    }
}
