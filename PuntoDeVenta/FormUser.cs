using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace PuntoDeVenta
{
    public partial class FormUser : Form
    {
        ConexionSQLNEG cn = new ConexionSQLNEG();


        public FormUser()
        {
            InitializeComponent();
            dataGridView1.DataSource = cn.ConsultaDT();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            cn.EliminarUsuario(textDni.Text);
            dataGridView1.DataSource = cn.ConsultaDT();
            textNombre.Clear();
            textApellido.Clear();
            textDni.Clear();
            textTelef.Clear();
            textUsuario.Clear();
            textContraseña.Clear();
        }

        private void Nuevo_Usuario_Click(object sender, EventArgs e)
        {
            //(nom,apel,tel,dni,user,pass
            cn.InsertarUsuario(textNombre.Text, textApellido.Text,  textDni.Text, textTelef.Text, textUsuario.Text, textContraseña.Text);
            dataGridView1.DataSource = cn.ConsultaDT();
            textNombre.Clear();
            textApellido.Clear();
            textDni.Clear();
            textTelef.Clear();
            textUsuario.Clear();
            textContraseña.Clear();
        }

        private void Modificar_usuario_Click(object sender, EventArgs e)
        {
            cn.ModificarUsuario(textNombre.Text, textApellido.Text, textDni.Text, textTelef.Text, textUsuario.Text, textContraseña.Text);
            dataGridView1.DataSource = cn.ConsultaDT();
            textNombre.Clear();
            textApellido.Clear();
            textDni.Clear();
            textTelef.Clear();
            textUsuario.Clear();
            textContraseña.Clear();
        }
    }
}
