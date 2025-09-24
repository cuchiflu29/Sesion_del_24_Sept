using System;
using System.Windows.Forms;

namespace Productos.DAO
{
    public class productoDAO
    {

        private static int TAM = 5;
        const int TAMAÑO = 10;
        private producto[]carrito= new producto[TAM];
        private int pos = 0;

        public void Agregar(producto prod)
        {
            try
            {
                carrito[pos++] = prod;
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show("No se pueden agregar más productos al carrito");
                
            }
        }
        public producto[] Vercarrito()
        {
            return carrito;
        }
    }
}