using System;
using System.Windows.Forms;

namespace Productos
{
    public partial class Form1 : Form
    {
        ProductoDAO dao = new ProductoDAO();
        private object tbPrecio;
        private object tbCodigo;

        public Form1()
        {
            InitializeComponent();
        }

        public object Toupper { get; private set; }

        public void LlenarGrid()
        {
            this.dvgRegistros.DataSource = dao.VerCarrito();
            this.dvgRegistros.Refresh();
        }
        private void btnRegistrar_Click(object sender, System.EventArgs e)
        {
            Productos prod = new Productos();
            prod.Nombre = tbNombre.Text,Toupper;
            prod.Codigo = tbCodigo.Text;
            prod.Precio = double.Parse(tbPrecio.Text);
            prod.IVA = cbIVA.Checked;
            dao.Agregar(prod);
            LlenarGrid();
        }
    }
}
