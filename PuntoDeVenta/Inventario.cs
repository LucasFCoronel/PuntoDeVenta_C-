using CapaNegocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PuntoDeVenta
{
    public partial class Inventario : Form
    {
        ConexionSQLNEG cn = new ConexionSQLNEG();
        public Inventario()
        {
            InitializeComponent();
            dataGridView2.DataSource = cn.ConsultaInvenDT();
        }

        private void Agregar_Click(object sender, EventArgs e)
        {
            //prod, categ, precio, cant, cod
            cn.InsertarProducto(textProduc.Text, textCate.Text, textPrecio.Text, textCant.Text, textCodigo.Text);
            dataGridView2.DataSource = cn.ConsultaInvenDT();
            textProduc.Clear();
            textCate.Clear();
            textPrecio.Clear(); 
            textCant.Clear();
            textCodigo.Clear(); 

        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cn.ModificarProducto(textProduc.Text, textCate.Text, textPrecio.Text, textCant.Text, textCodigo.Text);
            dataGridView2.DataSource = cn.ConsultaInvenDT();

            textProduc.Clear();
            textCate.Clear();
            textPrecio.Clear();
            textCant.Clear();
            textCodigo.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cn.EliminarProducto(textProduc.Text);
            dataGridView2.DataSource = cn.ConsultaInvenDT();

            textProduc.Clear();
            textCate.Clear();
            textPrecio.Clear();
            textCant.Clear();
            textCodigo.Clear();

        }
    }
}
