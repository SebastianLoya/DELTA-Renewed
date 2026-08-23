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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
            CargarAlumnos();
            CargarAsistencias();
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Presente");
            comboBox2.Items.Add("Falta");
            comboBox2.Items.Add("Retardo");
            comboBox2.Items.Add("Justificada");

            comboBox2.SelectedIndex = 0;

        }



        private void button2_Click(object sender, EventArgs e)
        {

            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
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

        private void label1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
        private void CargarAlumnos()
        {
            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT id, matricula, nombre, apellido FROM alumnos WHERE activo = 1";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                using (SQLiteDataReader lector = comando.ExecuteReader())
                {
                    comboBox1.Items.Clear();

                    while (lector.Read())
                    {
                        comboBox1.Items.Add(new Alumno
                        {
                            Id = Convert.ToInt32(lector["id"]),
                            Matricula = lector["matricula"].ToString(),
                            Nombre = lector["nombre"].ToString() + " " + lector["apellido"].ToString()
                        });
                    }
                }
            }
        }
        private class Alumno
        {
            public int Id { get; set; }
            public string Matricula { get; set; }
            public string Nombre { get; set; }

            public override string ToString()
            {
                return Nombre;
            }
        }
        private void CargarAsistencias()
        {
            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = "SELECT * FROM asistencias";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                using (SQLiteDataReader lector = comando.ExecuteReader())
                {
                    DataTable tabla = new DataTable();
                    tabla.Load(lector);

                    dataGridView1.DataSource = tabla;

                    MessageBox.Show("Registros encontrados: " + tabla.Rows.Count);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is Alumno alumno)
            {
                textBox1.Text = alumno.Matricula;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un alumno.");
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un estado.");
                return;
            }

            Alumno alumno = (Alumno)comboBox1.SelectedItem;

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = @"
            INSERT INTO asistencias
            (alumno_id, fecha, hora_entrada, estado)
            VALUES
            (@alumno_id, @fecha, @hora_entrada, @estado)";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@alumno_id", alumno.Id);
                    comando.Parameters.AddWithValue("@hora_entrada", DateTime.Now.ToString("HH:mm:ss"));
                    
                    comando.Parameters.AddWithValue("@estado", comboBox2.SelectedItem.ToString());
                 

                    comando.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Asistencia agregada correctamente.");

            CargarAsistencias();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una asistencia.");
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un estado.");
                return;
            }

            string estado = comboBox2.SelectedItem.ToString();

            // Solo permitimos cambiar entre Presente y Retardo
            if (estado != "Presente" && estado != "Retardo")
            {
                MessageBox.Show("Solo puedes seleccionar Presente o Retardo.");
                return;
            }

            // Obtener el ID de la asistencia seleccionada
            int idAsistencia = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["id"].Value
            );

            DialogResult resultado = MessageBox.Show(
                "¿Quieres cambiar el estado de esta asistencia a " + estado + "?",
                "Editar asistencia",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.No)
                return;

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = @"
            UPDATE asistencias
            SET estado = @estado
            WHERE id = @id";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);
                    comando.Parameters.AddWithValue("@id", idAsistencia);

                    int filas = comando.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Asistencia actualizada correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la asistencia.");
                    }
                }
            }

            CargarAsistencias();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una asistencia.");
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un estado.");
                return;
            }

            string estado = comboBox2.SelectedItem.ToString();

            // Obtener el ID de la asistencia seleccionada
            int idAsistencia = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["id"].Value
            );

            DialogResult resultado = MessageBox.Show(
                "¿Deseas cambiar la asistencia a: " + estado + "?",
                "Modificar asistencia",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (resultado == DialogResult.No)
                return;

            using (SQLiteConnection conexion = Conexion.ObtenerConexion())
            {
                string consulta = @"
            UPDATE asistencias
            SET estado = @estado
            WHERE id = @id";

                using (SQLiteCommand comando = new SQLiteCommand(consulta, conexion))
                {
                    comando.Parameters.AddWithValue("@estado", estado);
                    comando.Parameters.AddWithValue("@id", idAsistencia);

                    int filas = comando.ExecuteNonQuery();

                    if (filas > 0)
                    {
                        MessageBox.Show("Asistencia modificada correctamente.");
                    }
                    else
                    {
                        MessageBox.Show("No se encontró la asistencia.");
                    }
                }
            }

            CargarAsistencias();
        }
    }
}
                
            
        
    


