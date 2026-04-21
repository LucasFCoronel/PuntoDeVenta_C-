using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using  CapaDatos;
using CapaEntidades;

namespace CapaNegocio
{
    public class ConexionSQLNEG
    {
        ConexionSQL cn = new ConexionSQL();

        public int ConSQL (string user, string pass)
        {

            return cn.consultalogin(user, pass);
        } 

        public DataTable ConsultaDT ()
        {
            return cn.ConsultaUsuariosDG();
        }


        public int InsertarUsuario (string nom, string apel, string dni, string tel, string user, string pass)
        {
            
            return cn.InsertarUsuario (nom,apel,dni,tel, user,pass);
        }


        public int ModificarUsuario(string user, string pass, string nom, string apel, string tel, string dni)
        {
          
            return cn.ModificarUsuario(nom, apel, dni, tel, user, pass);
        }

        public int EliminarUsuario(string dni)
        {

            return cn.EliminarUsuario(dni);
        }
        public DataTable ConsultaInvenDT()
        {

            return cn.ConsultaInventarioDG();
        }

        public int InsertarProducto(string prod, string categ, string precio, string cant, string cod)
        {
            return cn.InsertarProducto(prod, categ, precio, cant, cod);
        }

        public int ModificarProducto(string prod, string categ, string precio, string cant, string cod)
        {
            return cn.ModificarProducto(prod, categ, precio, cant, cod);
        }
        public int EliminarProducto(string prod)
        {
            return cn.EliminarProducto(prod);
        }

        public DataTable ConsultaClientesDG()
        {
            return cn.ConsultaClientesDG();
        }
        public int AgregarClientes(string nom, string apell, string tele, string corr, string codicl, string desc, string cantidcomp)
        {
            return cn.AgregarClientes(nom, apell, tele, corr, codicl, desc, cantidcomp);
        }
        public int ModificarClientes(string nom, string apell, string tele, string corr, string codicl, string desc, string cantidcomp)
        {
            return cn.ModificarClientes(nom, apell, tele, corr, codicl, desc, cantidcomp);
        }
        public int EliminarCleinte(string codicl)
        {
            return cn.EliminarCleinte(codicl);
        }

        public string  consultafactura ()
        {
            return cn.consultafactura();
        }

        public Tuple<string, string, string> ConsultaInventario(string valor)
        {
            return cn.ConsultaInventario(valor);
        }





        public Tuple<string, double> consultacliente(string code)
        {
            return cn.consultacliente(code);
        }
        public void InsertarFactura(List<Factura> F)
        {
            cn.InsertarFactura(F);  
        }























    }
}
