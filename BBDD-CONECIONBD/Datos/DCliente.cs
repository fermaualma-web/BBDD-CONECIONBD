using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBDD_CONECIONBD.Datos
{
    internal class DCliente:Coneccion
    {
        private int id;
        private string nombres; 
        private string apellidos;
        private string numId;
        private string direccion;
        private string telefono;
        private string calificacion;

        private SqlCommand cmd;

        private DCliente(int id, string nombres, string apellidos, string numId, string direccion, string telefono, string calificacion)
        {
            this.id = id;
            this.nombres = nombres;
            this.apellidos = apellidos;
            this.numId = numId;
            this.direccion = direccion;
            this.telefono = telefono;
            this.calificacion = calificacion;
        }

        public int ID
        {
            
            get
            {
                return id;
            }

            set
            {
                id = value;
            }
        }

        public string NOMBRES
        {
            get
            {
                return nombres;
            }
            set
            {
                nombres = value;
            }

            public string NUM_ID
            {
                get
                {
                    return numId;
                }
                set
                {
                    numId = value;
                }
            }
             
             public string DIRECCION
                         {
                 get
                 {
                     return direccion;
                 }
                 set
                 {
                     direccion = value;
                 }
             }

             public string TELEFONO
                {
                    get
                    {
                        return telefono;
                    }
                    set
                    {
                        telefono = value;
                    }
              }
        
              public string CALIFICACION
              {
                  get
                  {
                      return calificacion;
                  }
                  set
                  {
                      calificacion = value;
                  }
                 
              }

        public bool crear()
        {
            try
            {
                cmd = new SqlCommand("INSERT INTO CLIENTES(NOMBRES,APELLIDOS,DIRECCION,TELEFONO,CALIFICACION)")
                "VALUES('" + nombres + "','" + apellidos + "','" + direccion + "','" + telefono + "','" + calificacion + "','" + numId + "')");

                cmd.Connection = bd;

                if (cmd.executeNonQuery() > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return false;
            }
            finally
            {
                desconectar();
            }
            
        }

    }
}
