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
    public partial class Login : Form
    {
        ConexionSQLNEG cn = new ConexionSQLNEG();
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Btn_Salir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void Btn_Entrar_Click(object sender, EventArgs e)
        {
            if (cn.ConSQL(TB_usuario.Text, TB_contras.Text) ==1)
            {
                MessageBox.Show("El usuario ha sido encontrado");
                this.Hide();
             

                ventanaprincipal V1 = new ventanaprincipal();
                V1.Show();

            }
            else
            {
                MessageBox.Show("El usuario no fue encontrado");
            }
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
