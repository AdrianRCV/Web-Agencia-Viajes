using library.CAD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    public class ValoracionEN
    {
        private int _idvaloracion;
        public int Idvaloracion
        {
            get { return _idvaloracion; }
            set { _idvaloracion = value; }
        }

        private int _idusuario;
        public int Idusuario
        {
            get { return _idusuario; }
            set { _idusuario = value; }
        }

        private int _idbillete;
        public int Idbillete
        {
            get { return _idbillete; }
            set { _idbillete = value; }
        }

        private int _puntuacion;
        public int Puntuacion
        {
            get { return _puntuacion; }
            set { _puntuacion = value; }
        }

        private string _comentario;
        public string Comentario
        {
            get { return _comentario; }
            set { _comentario = value; }
        }

        // Constructor vacio 
        public ValoracionEN() { }

        // Constructor que inializa todos los atributos de una valoracion
        public ValoracionEN(int idvaloracion, int idusuario, int idbillete,
            int puntuacion, string comentario)
        {
            _idvaloracion = idvaloracion;
            _idusuario = idusuario;
            _idbillete = idbillete;
            _puntuacion = puntuacion;
            _comentario = comentario;
        }

        // Crea una nueva valoracion en la base de datos
        public bool create()
        {
            ValoracionCAD cad = new ValoracionCAD();
            return cad.CreateValoracion(this);
        }

        // Lee y devuelve una valoracion segun su ID
        public ValoracionEN read()
        {
            ValoracionCAD cad = new ValoracionCAD();
            return cad.ReadValoracion(this.Idvaloracion);
        }

        // Actualiza los datos de una valoracion
        public bool update()
        {
            ValoracionCAD cad = new ValoracionCAD();
            return cad.UpdateValoracion(this);
        }

        // Elimina una valoracion de la base de datos
        public bool delete()
        {
            ValoracionCAD cad = new ValoracionCAD();
            return cad.DeleteValoracion(this);
        }
    }
}
