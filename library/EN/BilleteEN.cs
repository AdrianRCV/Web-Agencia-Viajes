using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace library.EN
{
    // EN (Entidad de Negocio) para la entidad Billete
    public class BilleteEN
    {
        // Atributos de la entidad Billete correnpondientes a las columnas de la tabla Billetes en la base de datos
        private int id_billete;
        private int id_agencia;
        private int id_transporte;
        private int id_ruta;
        private int id_categoria;
        private int id_oferta;
        private float precio_base;
        private DateTime fecha_viaje;

        // Propiedades públicas para acceder a los atributos privados
        public int ID_billete { get => id_billete; set => id_billete = value; }
        public int Id_agencia { get => id_agencia; set => id_agencia = value; }
        public int Id_transporte { get => id_transporte; set => id_transporte = value; }
        public int Id_ruta { get => id_ruta; set => id_ruta = value; }
        public int Id_categoria { get => id_categoria; set => id_categoria = value; }
        public int Id_oferta { get => id_oferta; set => id_oferta = value; }
        public float Precio_base { get => precio_base; set => precio_base = value; }
        public DateTime Fecha_viaje { get => fecha_viaje; set => fecha_viaje = value; }

        //Constructor por defecto que inicializa los atributos con valores predeterminados
        public BilleteEN()
        {
            id_billete = 0;
            id_agencia = 0;
            id_transporte = 0;
            id_categoria = 0;
            id_ruta = 0;
            id_oferta = 0;
            precio_base = 0;
            fecha_viaje = DateTime.Now;
        }

        //Constructor con parámetros para inicializar los atributos con valores específicos
        public BilleteEN(int ID, int id_agencia, int id_transporte, int id_ruta, int id_categoria, int id_oferta, float precio_base, DateTime fecha_viaje)
        {
            this.id_billete = ID;
            this.id_agencia = id_agencia;
            this.id_transporte = id_transporte;
            this.id_ruta = id_ruta;
            this.id_categoria = id_categoria;
            this.id_oferta = id_oferta;
            this.precio_base = precio_base;
            this.fecha_viaje = fecha_viaje;
        }

        // Métodos CRUD (Create, Read, Update, Delete) que interactúan con la capa de acceso a datos (CAD)
        public void create()
        {
            CAD.CADBIllete billeteCAD = new CAD.CADBIllete();
            billeteCAD.Create(this);
        }

        public void read()
        {
            CAD.CADBIllete billeteCAD = new CAD.CADBIllete();
            billeteCAD.Read(this);
        }

        public void update()
        {
            CAD.CADBIllete billeteCAD = new CAD.CADBIllete();
            billeteCAD.Update(this);
        }


        public void delete()
        {
            CAD.CADBIllete billeteCAD = new CAD.CADBIllete();
            billeteCAD.Delete(this);
        }

    }    
}
