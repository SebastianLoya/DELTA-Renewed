using Delta;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELTA
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Ingrese un usuario y una contraseña.");
                return;
            }

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string verificar = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario";

                using (SQLiteCommand comandoVerificar = new SQLiteCommand(verificar, conexion))
                {
                    comandoVerificar.Parameters.AddWithValue("@usuario", textBox1.Text);

                    int existe = Convert.ToInt32(comandoVerificar.ExecuteScalar());

                    if (existe > 0)
                    {
                        MessageBox.Show("El usuario ya existe.");
                        return;
                    }
                }

                string insertar = "INSERT INTO Usuarios (Usuario, Contrasena) VALUES (@usuario, @contrasena)";

                using (SQLiteCommand comando = new SQLiteCommand(insertar, conexion))
                {
                    comando.Parameters.AddWithValue("@usuario", textBox1.Text);
                    comando.Parameters.AddWithValue("@contrasena", textBox2.Text);

                    comando.ExecuteNonQuery();
                }

                MessageBox.Show("Usuario creado correctamente.");

                textBox1.Clear();
                textBox2.Clear();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
    
}
