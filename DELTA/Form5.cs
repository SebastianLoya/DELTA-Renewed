using Delta;
using DELTA;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DELTA
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
        
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form9 form9 = new Form9();
            form9.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            CargarClases();
        }
        private void CargarClases()
        {
            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT * FROM clases";

                using (SQLiteDataAdapter adaptador = new SQLiteDataAdapter(consulta, conexion))
                {
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dataGridView1.DataSource = tabla;

                    // Ajustar columnas al tamaño del DataGridView
                    dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                    // No permitir editar directamente las celdas
                    dataGridView1.ReadOnly = true;

                    // Seleccionar una fila completa
                    dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    // No permitir seleccionar varias filas
                    dataGridView1.MultiSelect = false;

                    // Altura de las filas
                    dataGridView1.RowTemplate.Height = 35;

                    // Color de fondo
                    dataGridView1.BackgroundColor = Color.White;

                    // Quitar borde exterior
                    dataGridView1.BorderStyle = BorderStyle.None;

                    // Encabezados
                    dataGridView1.EnableHeadersVisualStyles = false;
                    dataGridView1.ColumnHeadersDefaultCellStyle.BackColor =
                        Color.FromArgb(31, 41, 55);

                    dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                        new Font("Segoe UI", 10, FontStyle.Bold);

                    dataGridView1.ColumnHeadersDefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;

                    dataGridView1.ColumnHeadersHeight = 40;

                    // Filas
                    dataGridView1.DefaultCellStyle.Font =
                        new Font("Segoe UI", 10);

                    dataGridView1.DefaultCellStyle.ForeColor =
                        Color.FromArgb(40, 40, 40);

                    dataGridView1.DefaultCellStyle.BackColor =
                        Color.White;

                    dataGridView1.DefaultCellStyle.SelectionBackColor =
                        Color.FromArgb(59, 130, 246);

                    dataGridView1.DefaultCellStyle.SelectionForeColor =
                        Color.White;

                    // Filas alternadas
                    dataGridView1.AlternatingRowsDefaultCellStyle.BackColor =
                        Color.FromArgb(243, 244, 246);

                    // Centrar contenido
                    dataGridView1.DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "INSERT INTO clases (Nombre, Profesor, Grupo) VALUES (@nombre, @profesor, @grupo)";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", textBox1.Text);
                    comando.Parameters.AddWithValue("@profesor", textBox2.Text);
                    comando.Parameters.AddWithValue("@grupo", textBox3.Text);

                    comando.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Clase agregada correctamente.");

            CargarClases();

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una clase.");
                return;
            }

            int id = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["ID"].Value
            );

            DialogResult resultado = MessageBox.Show(
                "¿Está seguro de eliminar esta clase?",
                "Eliminar clase",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.No)
            {
                return;
            }

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "DELETE FROM clases WHERE ID = @id";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@id", id);
                    comando.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Clase eliminada correctamente.");

            CargarClases();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Editar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una clase para editar.");
                return;
            }

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = @"UPDATE clases 
                            SET Nombre = @nombre,
                                Profesor = @profesor,
                                Grupo = @grupo
                            WHERE ID = @id";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@nombre", textBox1.Text);
                    comando.Parameters.AddWithValue("@profesor", textBox2.Text);
                    comando.Parameters.AddWithValue("@grupo", textBox3.Text);
                    comando.Parameters.AddWithValue("@id", id);

                    comando.ExecuteNonQuery();
                }
            }

            CargarClases();
            MessageBox.Show("Clase modificada correctamente.");
        }
    }
}
