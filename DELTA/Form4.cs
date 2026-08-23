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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }
        private void CargarTareas()
        {
            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT * FROM tareas";

                using (SQLiteDataAdapter adaptador = new SQLiteDataAdapter(consulta, conexion))
                {
                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dataGridView1.DataSource = tabla;
                    dataGridView1.Columns["id_tarea"].Visible = false;
                }
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            CargarTareas();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Complete todos los campos.");
                return;
            }

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "INSERT INTO tareas (titulo, descripcion, fecha) VALUES (@titulo, @descripcion, @fecha)";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@titulo", textBox1.Text);
                    comando.Parameters.AddWithValue("@descripcion", textBox2.Text);
                    comando.Parameters.AddWithValue("@fecha", dateTimePicker1.Value.ToString("yyyy-MM-dd"));

                    comando.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Tarea agregada correctamente.");

            CargarTareas();

            textBox1.Clear();
            textBox2.Clear();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            // Verificar que haya una fila seleccionada
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Seleccione una tarea.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                // Obtener el ID de la tarea seleccionada
                int id = Convert.ToInt32(
                    dataGridView1.SelectedRows[0].Cells["id_tarea"].Value
                );

                // Confirmar eliminación
                DialogResult resultado = MessageBox.Show(
                    "¿Está seguro de eliminar esta tarea?",
                    "Eliminar tarea",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (resultado != DialogResult.Yes)
                {
                    return;
                }

                // Obtener conexión
                using (SQLiteConnection conexion = Conexion.ObtenerConexion())
                {
                    string consulta = "DELETE FROM tareas WHERE id_tarea = @id";

                    using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                    {
                        comando.Parameters.Add("@id", DbType.Int32).Value = id;

                        // Ejecutar DELETE
                        int filasEliminadas = comando.ExecuteNonQuery();

                        // Comprobar si realmente se eliminó
                        if (filasEliminadas > 0)
                        {
                            MessageBox.Show(
                                "Tarea eliminada correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        else
                        {
                            MessageBox.Show(
                                "No se encontró la tarea con el ID: " + id,
                                "Aviso",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }
                    }
                }

                // Actualizar el DataGridView
                CargarTareas();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al eliminar la tarea:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
         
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

        private void button8_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT * FROM tareas WHERE fecha = @fecha";

                using (SQLiteDataAdapter adaptador = new SQLiteDataAdapter(consulta, conexion))
                {
                    adaptador.SelectCommand.Parameters.AddWithValue(
                        "@fecha",
                        dateTimePicker1.Value.ToString("yyyy-MM-dd")
                    );

                    DataTable tabla = new DataTable();
                    adaptador.Fill(tabla);

                    dataGridView1.DataSource = tabla;

                    dataGridView1.Columns["id_tarea"].Visible = false;
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
           
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    }
}
