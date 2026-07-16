using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    public class PreguntaEN
    {
        private int id;
        private string pregunta;
        private string respuesta;
        

        public int Id { get => id; set => id = value; }
        public string Pregunta { get => pregunta; set => pregunta = value; }
        public string Respuesta { get => respuesta; set => respuesta = value; }

        

        // Constructor vacío (necesario para serialización y EF)
        public PreguntaEN() { }

        // Constructor de conveniencia
        public PreguntaEN(int id, string pregunta, string respuesta)
        {
            this.Id = id;
            this.Pregunta = pregunta;
            this.Respuesta = respuesta;
        }
    }
}
