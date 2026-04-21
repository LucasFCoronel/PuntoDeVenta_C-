using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using CapaEntidades;

namespace CapaDatos
{
    public class ConexionSQL
    {
        static string conexionstring = "server=DESKTOP-HJB2F9B\\SQLEXPRESS; database=DB_Sistema_de_Ventas; integrated security = true";
        
        SqlConnection con = new SqlConnection(conexionstring);

        public  int consultalogin (string Usuario, string Contrasena)
        {
            int contador;
             con.Open();
            string Consulta= "Select Count(*) From Persona where Usuario = '"+Usuario+"'" +
                "and contrasena= '" +Contrasena+"'";
            SqlCommand cmd = new SqlCommand(Consulta, con);
            contador = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return contador; 
        }
        
        public int InsertarUsuario (string nom, string apel, string dni, string tel, string user, string pass)
        {
            int flag = 0;
            con.Open();
            string query = "insert into Persona values ('"+nom+"','"+apel+"','"+dni+"','"+tel+"','"+user+"','"+pass+"')";
            SqlCommand cmd = new SqlCommand (query,con);
            flag = cmd.ExecuteNonQuery ();
            con.Close ();   
            return flag;
        }


        public int ModificarUsuario(string nom, string apel, string dni, string tel, string user, string pass)
        {
            int flag = 0;
            con.Open();
            string query = "Update Persona set Nombre='" + nom + "', Apellidos='" + apel +"',Telefono='"+tel+"',Usuario='"+user+"',Contraseña='"+pass+"'where Dni='"+dni+"'";                    
            SqlCommand cmd= new SqlCommand (query,con);
            flag = cmd.ExecuteNonQuery ();
            con.Close ();
            return flag;
        }

        public int EliminarUsuario( string dni)
        {
            int flag =0;
            con.Open ();
            string query = "Delete from Persona where dni= '" + dni + "'";
            SqlCommand cmd =new SqlCommand (query,con);
            flag = cmd.ExecuteNonQuery ();
            con.Close ();
            return flag;
        }

        public DataTable ConsultaUsuariosDG ()
        {
            string query = "select * from Persona";
            SqlCommand cmd = new SqlCommand(query,con);
            SqlDataAdapter data = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            data.Fill(tabla);

            return tabla;
        }
        public int InsertarProducto(string prod, string categ, string precio, string cant, string cod)
        {
            int flag = 0;
            con.Open();
            string query = "insert into Inventario values ('" + prod + "','" + categ + "','" + precio + "','" + cant + "','" + cod + "')";
            SqlCommand cmd = new SqlCommand(query, con);
            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }
        public int ModificarProducto(string prod, string categ, string precio, string cant, string cod)
        {
            int flag = 0;
            con.Open();
            string query = "Update Inventario set categoria='" + categ + "', precio='" + precio + "',cantidad='" + cant + "',codigo='" + cod + "'where Producto='" + prod + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        public int EliminarProducto(string prod)
        {
            int flag = 0;
            con.Open();
            string query = "Delete from Inventario where producto= '" + prod + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }

        public DataTable ConsultaInventarioDG()
        {
            string query = "select * from Inventario";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter data = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            data.Fill(tabla);

            return tabla;
        }

        public int AgregarClientes (string nom, string apell, string tele, string corr, string codicl, string desc, string cantidcomp)
        {
            int flag = 0;
            con.Open();
            string query = "insert into Clientes values ('" + nom + "','" + apell + "','" + tele + "','" + corr + "','" + codicl + "','"+desc+"','"+cantidcomp+"')";
            SqlCommand cmd = new SqlCommand(query, con);
            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;

        }

        public int ModificarClientes(string nom, string apell, string tele, string corr, string codicl, string desc, string cantidcomp)
        {
            int flag = 0;
            con.Open();
            string query = "Update Clientes set NombreCliente='" + nom + "', ApellidoCliente='" + apell + "',TelefonoCliente='" + tele + "',correoc='" + corr +"', descuento='"+desc+ "', cantidadcompras='" + cantidcomp + "'where codigocliente='" + codicl + "'";                                            
            SqlCommand cmd = new SqlCommand(query, con);
            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;

        }
        public int EliminarCleinte(string codicl)
        {
            int flag = 0;
            con.Open();
            string query = "Delete from Clientes where codigocliente= '" + codicl + "'";
            SqlCommand cmd = new SqlCommand(query, con);
            flag = cmd.ExecuteNonQuery();
            con.Close();
            return flag;
        }


        public DataTable ConsultaClientesDG()
        {
            string query = "select * from Clientes";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter data = new SqlDataAdapter(cmd);
            DataTable tabla = new DataTable();
            data.Fill(tabla);

            return tabla;
        }

        public  string consultafactura()
        {
            con.Open();
            string resultado = "Null";
            string query = "select(select distinct top 1 NumFactura from Facturacion order by NumFactura desc) + 1 as NumFactura";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataReader reg = cmd.ExecuteReader();

            if (reg.Read())
            {
                resultado= reg["NumFactura"].ToString();
            }
          
            con.Close();
            return resultado;
        }

        public Tuple<string, string, string> ConsultaInventario(string valor)
        {
            con.Open();
            string resultado = "Null";
            string resultado1 = "Null";
            string resultado2 = "Null";

            string query = "SELECT * FROM Inventario WHERE Codigo = @valorInt OR Producto = @valorNChar";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                int codigo;
                if (int.TryParse(valor, out codigo))
                {
                    cmd.Parameters.AddWithValue("@valorInt", codigo);
                    cmd.Parameters.AddWithValue("@valorNChar", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@valorInt", DBNull.Value);
                    cmd.Parameters.AddWithValue("@valorNChar", valor);
                }

                using (SqlDataReader reg = cmd.ExecuteReader())
                {
                    if (reg.Read())
                    {
                        resultado = reg["Producto"].ToString();
                        resultado1 = reg["Precio"].ToString();
                        resultado2 = reg["Codigo"].ToString() ;
                    }
                }
            }

            con.Close();
            return Tuple.Create(resultado, resultado1, resultado2);
        }

        public Tuple<string, double> consultacliente(string codigo)
        {


            con.Open();
             string resultado = "Null";
             double resultado1 = 0;
             string query = "select [NombreCliente] + ' '+[ApellidoCliente] as Nombre , [Descuento] from Clientes where [CodigoCliente]='"+codigo+"'";
             SqlCommand cmd = new SqlCommand(query, con);
             SqlDataReader reg = cmd.ExecuteReader();

             if (reg.Read())
             {
                 resultado = reg["Nombre"].ToString();
                 resultado1 = double.Parse (reg["Descuento"].ToString());
             }
             con.Close();
             return Tuple.Create(resultado, resultado1);
        }



        public void InsertarFactura(List<Factura> F)
{
    con.Open();

    foreach (Factura fact in F)
    {
        string query = "INSERT INTO Facturacion (Codigo, Producto, PrecioxUnid, Cantidad, Cliente, DescuentoCliente, MontoTotal, NumFactura) " +
                       "VALUES (@Codigo, @Producto, @PrecioxUnid, @Cantidad, @Cliente, @DescuentoCliente, @MontoTotal, @NumFactura)";

        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@Codigo", fact.Codigo);
            cmd.Parameters.AddWithValue("@Producto", fact.Producto);
            cmd.Parameters.AddWithValue("@PrecioxUnid", Convert.ToDouble(fact.PrecioxUnidad));
            cmd.Parameters.AddWithValue("@Cantidad", Convert.ToInt32(fact.Cantidad));
            cmd.Parameters.AddWithValue("@Cliente", fact.Cliente);
            cmd.Parameters.AddWithValue("@DescuentoCliente", Convert.ToDouble(fact.Clientedesc));
            cmd.Parameters.AddWithValue("@MontoTotal", Convert.ToDouble(fact.Total));
            cmd.Parameters.AddWithValue("@NumFactura", Convert.ToInt32(fact.NFactura1));

            // Ejecutar la consulta
            cmd.ExecuteNonQuery();
        }
    }

    con.Close();
}


















    }
}
