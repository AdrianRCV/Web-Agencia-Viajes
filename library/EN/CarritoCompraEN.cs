using System;
using System.Collections.Generic;
using System.Data;
using library.CAD;

namespace library.EN
{
    // Clase de entidad que representa el carrito de compra de un usuario
    // Actúa como intermediario entre la capa web y la capa de acceso a datos (CAD)
    public class CarritoCompraEN
    {
        private int idCarrito;
        private int usuarioId;
        private DateTime fechaCreacion;

        public int IdCarrito { get => idCarrito; set => idCarrito = value; }
        public int UsuarioId { get => usuarioId; set => usuarioId = value; }
        public DateTime FechaCreacion { get => fechaCreacion; set => fechaCreacion = value; }

        public CarritoCompraEN()
        {
            idCarrito = 0;
            usuarioId = 0;
        }

        public CarritoCompraEN(int idCarrito, int usuarioId)
        {
            this.idCarrito = idCarrito;
            this.usuarioId = usuarioId;
        }

        // Crea un nuevo carrito en la BD para este usuario
        public bool Create()
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            return cad.Create(this);
        }

        // Carga los datos del carrito desde la BD
        public bool Read()
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            return cad.Read(this);
        }

        public bool Update()
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            return cad.Update(this);
        }

        // Vacía el carrito eliminando todos sus billetes
        public bool Delete()
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            return cad.Delete(this);
        }

        // Añade un billete al carrito del usuario actual
        public void InsertarBillete(int idBillete)
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            cad.InsertarEnCarrito(this.usuarioId, idBillete);
        }

        // Elimina un billete concreto del carrito del usuario actual
        public void EliminarBillete(int idBillete)
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            cad.EliminarDelCarrito(this.usuarioId, idBillete);
        }

        // Devuelve una tabla con todos los billetes del carrito y sus datos
        public DataTable ObtenerContenido()
        {
            CarritoCompraCAD cad = new CarritoCompraCAD();
            return cad.ObtenerCarritoUsuario(this.usuarioId);
        }
    }
}