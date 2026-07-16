using System;

namespace library.EN
{
    // Clase de entidad que representa una agencia de viajes
    // Actúa como intermediario entre la capa web y la capa de acceso a datos (CAD)
    public class AgenciaEN
    {
        private int id_agencia;
        private string nombre;

        public int Id_agencia
        {
            get => id_agencia;
            set => id_agencia = value;
        }

        public string Nombre
        {
            get => nombre;
            set => nombre = value;
        }
        
        public AgenciaEN()
        {
            id_agencia = 0;
            nombre = "";
        }

        public AgenciaEN(int id_agencia, string nombre)
        {
            this.id_agencia = id_agencia;
            this.nombre = nombre;
        }

        // Llama al CAD para insertar esta agencia en la BD
        public void create()
        {
            CAD.AgenciaCAD cad = new CAD.AgenciaCAD();
            cad.Create(this);
        }

        // Llama al CAD para cargar los datos de esta agencia desde la BD
        public void read()
        {
            CAD.AgenciaCAD cad = new CAD.AgenciaCAD();
            cad.Read(this);
        }

        // Llama al CAD para actualizar los datos de esta agencia en la BD
        public void update()
        {
            CAD.AgenciaCAD cad = new CAD.AgenciaCAD();
            cad.Update(this);
        }

        // Llama al CAD para eliminar esta agencia de la BD
        public void delete()
        {
            CAD.AgenciaCAD cad = new CAD.AgenciaCAD();
            cad.Delete(this);
        }
    }
}