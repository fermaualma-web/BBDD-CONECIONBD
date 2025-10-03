using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBDD_CONECIONBD.Datos
{
    internal class Coneccion
    {
        protected SqlConnection db = new SqlConnection("Data Source=DESKTOP-M7R90R4\\SQLEXPRESS;Initial Catalog=tienda;Integrated Security=True;Encrypt=False");


        public bool conectar()
        {
            try
            {
                db.Open();
                
                if (db.State == ConnectionState.Open)
                {
                    return true;
                }

            }
            catch (Exception ex)
            {
                messagebox.show("Error al conectar: "  ex.Message);
                return false;
            }


        }

        public void desconectar()
        {
            try
            {
                if (db.State == ConnectionState.Open)
                {
                    db.Close();
                }
            }
            catch (Exception ex)
            {
                messagebox.show("Error al desconectar: "  ex.Message);

            }
}
