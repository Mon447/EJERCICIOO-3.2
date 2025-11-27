using System;
using System.Collections.Generic;

namespace InventarioApp
{
    public class Inventario
    {
        private Dictionary<string, int> productos;

        public Inventario()
        {
            productos = new Dictionary<string, int>();
        }

        public bool AgregarProducto(string codigo, int cantidad)
        {
            if (productos.ContainsKey(codigo))
                return false; 

            productos[codigo] = cantidad;
            return true;
        }

        public int? ConsultarDisponibilidad(string codigo)
        {
            if (productos.TryGetValue(codigo, out int cantidad))
                return cantidad;

            return null; 
        }

        public bool ModificarStock(string codigo, int nuevaCantidad)
        {
            if (!productos.ContainsKey(codigo))
                return false;

            productos[codigo] = nuevaCantidad;
            return true;
        }

        public bool EliminarAgotado(string codigo)
        {
            if (productos.TryGetValue(codigo, out int cantidad) && cantidad == 0)
            {
                productos.Remove(codigo);
                return true;
            }
            return false;
        }

        public Dictionary<string, int> ObtenerInventario()
        {
            
            return new Dictionary<string, int>(productos);
        }
    }
}