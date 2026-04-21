using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.XPath;
using CapaNegocio;
using CapaEntidades;
using System.Drawing.Printing;

namespace PuntoDeVenta
{
    

    public partial class ventanaprincipal : Form
    {
        ConexionSQLNEG cn = new ConexionSQLNEG();
        private DataTable dt;
        private double subtotal = 0;
        private double total = 0;
        private double descuento=0;
        private string NombreClient = "";
       


        public ventanaprincipal()
        {
            InitializeComponent();
            dt= new DataTable();
            dt.Columns.Add("codigo");
            dt.Columns.Add("Producto");
            dt.Columns.Add("Precio x Unidad");
            dt.Columns.Add("Cantidad");
            dt.Columns.Add("Descuento");
            dt.Columns.Add("Precio Total");

            dataGridView3.DataSource = dt;
            textnumfac.Text = cn.consultafactura();
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void usuarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormUser V1 = new FormUser ();
            this.Hide();
            V1.ShowDialog();
            this.Show ();

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void inventarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Inventario V1 = new Inventario();
            this.Hide();
            V1.ShowDialog();
            this.Show();
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Clientes V1 = new Clientes();
            this.Hide();
            V1.ShowDialog();
            this.Show();

        }

        private void impDeVentaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
        private void impVentaYDescChanged(object sender, EventArgs e)
        {
          
        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            if (textCodigoProducto.Text != "" && textCantidad.Text != "")
            {

                var resultado = cn.ConsultaInventario(textCodigoProducto.Text);


                if (resultado.Item1 != "Null" && resultado.Item2 != "Null"/* && resultado.Item1 != cadena && resultado.Item2 != cadena */ )
                {
                    decimal precioUnitario = decimal.Parse(resultado.Item2);
                    int cantidad = Int32.Parse(textCantidad.Text);

                    DataRow row = dt.NewRow();
                    row["Codigo"] = resultado.Item3;


                  

                    row["Producto"] = resultado.Item1;
                    row["Precio x Unidad"] = resultado.Item2;
                    row["Cantidad"] = textCantidad.Text;
                    row["Descuento"] = text_Descuento.Text;
                    row["Precio Total"] = cantidad * precioUnitario;

                    dt.Rows.Add(row);

                    decimal impuesto = decimal.Parse(text_Impuesto.Text) / 100; // Convertir el impuesto a proporción (ej. 8% -> 0.08)
                    decimal subtotal = decimal.Parse(labelsubtotal.Text);
                    // Calcular subtotal
                    subtotal += (cantidad * precioUnitario);

                    // Calcular total con impuesto y descuento
                    decimal totalSinDescuento = subtotal + (subtotal * impuesto);
                    decimal descuento = decimal.Parse(text_Descuento.Text);
                    decimal totalConDescuento = descuento == 0 ? totalSinDescuento : totalSinDescuento - (totalSinDescuento * (descuento / 100m));

                    labelsubtotal.Text = subtotal.ToString("N2");
                    labeltotal.Text = totalConDescuento.ToString("N2");

                    textCodigoProducto.Clear();
                    textCantidad.Clear();
                }

                else
                {
                    MessageBox.Show("El producto no existe en el inventario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            else
            {
                MessageBox.Show("Ingrese el codigo del producto y cantidad");
            }


        }


        private void ventanaprincipal_Load(object sender, EventArgs e)
        {

        }

        private void labelsubtotal_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var resultado2 = cn.consultacliente(textcodcliente.Text);
            textclienteinfo.Text = resultado2.Item1;
            NombreClient=textclienteinfo.Text;
            textdescuentocliente.Text = Convert.ToString(resultado2.Item2);
            descuento = resultado2.Item2;
            
         
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            List <Factura> listfact = new List<Factura>();
            foreach (DataRow row in dt.Rows)
            {
                Factura fact = new Factura();


                fact.Codigo =row["Codigo"].ToString();
                fact.Producto = row["Producto"].ToString();
                fact.PrecioxUnidad = row["Precio x Unidad"].ToString();
                fact.Cantidad = row["Cantidad"].ToString();
                fact.Descuento = row["Descuento"].ToString();
                fact.PrecioTotal = row["Precio Total"].ToString();
                fact.Subtotal = subtotal.ToString();
                fact.Cliente = NombreClient.ToString();
                fact.Clientedesc = descuento.ToString();
                fact.Total = total.ToString();
                fact.NFactura1= textnumfac.Text.ToString();


                listfact.Add(fact);
            }
            cn.InsertarFactura(listfact);
            textnumfac.Text = cn.consultafactura();

            LimpiarCampos();
            // impresion proceso

            printDocument1 = new PrintDocument();
            PrinterSettings ps = new PrinterSettings(); 
            printDocument1.PrinterSettings = ps;
            printDocument1.PrintPage += Imprimir;
            printDocument1.Print();


           
        }

        private void LimpiarCampos ()
        {
            textcodcliente.Clear(); 
            text_Impuesto.Clear();
            textdescuentocliente.Clear();
            text_Descuento.Clear();
            textclienteinfo.Clear();
            

        }
            private void Imprimir(object sender, PrintPageEventArgs e)
            {
                Font font = new Font("Arial", 14);
                int ancho = 600;
                int y = 20;

                e.Graphics.DrawString("---Punto De Ventas Lucas---", font, Brushes.Black, new RectangleF(0,y += 20,ancho, 20));
                e.Graphics.DrawString("Factura#"+textnumfac.Text, font, Brushes.Black, new RectangleF(0, y += 20, ancho, 20));
                e.Graphics.DrawString("Cliente:"+NombreClient.ToString(), font, Brushes.Black, new RectangleF(0, y += 20, ancho, 20));
                e.Graphics.DrawString("--Producto--", font, Brushes.Black, new RectangleF(0, y += 30, ancho, 20));

                foreach (DataRow row in dt.Rows)
                {
                    e.Graphics.DrawString(row["Codigo"].ToString()+ " "+ row["Producto"].ToString() +" "+ row["Precio Total"].ToString(), font, Brushes.Black, new RectangleF(0, y +=20, ancho, 20));

                }

                e.Graphics.DrawString("Subtotal" + subtotal.ToString(), font, Brushes.Black, new RectangleF(0, y += 30, ancho, 20));
                e.Graphics.DrawString("---/ TOTAL /---: $" + total.ToString(), font, Brushes.Black, new RectangleF(0, y += 20, ancho, 20));
                e.Graphics.DrawString("---Muchas gracias por su compra---", font, Brushes.Black, new RectangleF(0, y += 50, ancho, 20));
            }

        private void textCodigoProducto_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
