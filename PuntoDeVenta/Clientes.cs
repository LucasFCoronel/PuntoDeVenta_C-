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
    public partial class Clientes : Form
    {
        ConexionSQLNEG cn = new ConexionSQLNEG();
        public Clientes()
        {
            InitializeComponent();
            dataGridView4.DataSource = cn.ConsultaClientesDG();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //nom, apell, tele, corr, codicl, desc, cantidcomp
            cn.AgregarClientes(textNombreCliente.Text,textApellidoCliente.Text,textTelefono.Text,textCorreo.Text, textCodigo.Text,textDescuento.Text,textCantidadComp.Text);
            dataGridView4.DataSource = cn.ConsultaClientesDG();
            textNombreCliente.Clear();
            textApellidoCliente.Clear();
            textTelefono.Clear();
            textCorreo.Clear();
            textCodigo.Clear();
            textDescuento.Clear();
            textCantidadComp.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cn.ModificarClientes(textNombreCliente.Text, textApellidoCliente.Text, textTelefono.Text, textCorreo.Text, textCodigo.Text, textDescuento.Text, textCantidadComp.Text);
            dataGridView4.DataSource = cn.ConsultaClientesDG();
            textNombreCliente.Clear();
            textApellidoCliente.Clear();
            textTelefono.Clear();
            textCorreo.Clear();
            textCodigo.Clear();
            textDescuento.Clear();
            textCantidadComp.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            cn.EliminarCleinte(textCodigo.Text);
            dataGridView4.DataSource = cn.ConsultaClientesDG();
            textNombreCliente.Clear();
            textApellidoCliente.Clear();
            textTelefono.Clear();
            textCorreo.Clear();
            textCodigo.Clear();
            textDescuento.Clear();
            textCantidadComp.Clear();
        }
    }
}
