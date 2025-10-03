using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace BBDD_CONECIONBD
{
    public partial class Form1 : Form
    {
        //private SqlConnection conexion = new SqlConnection("Data Source=DESKTOP-M7R90R4\\SQLEXPRESS;Initial Catalog=tienda;Integrated Security=True;Encrypt=False");
        public Form1()
        {
            InitializeComponent();
        }

        private void btnconectar_Click(object sender, EventArgs e)
        {
            try
            {
                conexion.Open();
                if (conexion.State == ConnectionState.Open)
                {
                    MessageBox.Show("Conexión establecida");
                }
                //conexion.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar: " + ex.Message);
            }
            finally
            {                
                conexion.Close();
            }

        }
    }
}
