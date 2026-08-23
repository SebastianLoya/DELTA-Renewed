using Delta;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DELTA
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=@usuario AND Contrasena=@contrasena";

                SQLiteCommand comando = new SQLiteCommand(consulta, conexion);

                comando.Parameters.AddWithValue("@usuario", textBox1.Text);
                comando.Parameters.AddWithValue("@contrasena", textBox2.Text);

                int existe = Convert.ToInt32(comando.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Bienvenido");

                    Form2 menu = new Form2();
                    menu.Show();

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form3 registro = new Form3();
            registro.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
