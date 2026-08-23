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
    public partial class Form9 : Form
    {
        private const int ID_USUARIO = 1;

        public Form9()
        {
            InitializeComponent();
            CargarPerfil();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
        string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Complete todos los campos.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                using (SQLiteConnection conexion = Conexion.ObtenerConexion())
                using (SQLiteTransaction transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        string usuarioNuevo = textBox1.Text.Trim();
                        string contrasenaNueva = textBox2.Text;

                        // 1. Eliminar otros registros que tengan el mismo usuario.
                        string eliminarDuplicados = @"
                    DELETE FROM Usuarios
                    WHERE Usuario = @usuario
                    AND ID <> 1";

                        using (SQLiteCommand eliminar =
                               new SQLiteCommand(
                                   eliminarDuplicados,
                                   conexion,
                                   transaccion))
                        {
                            eliminar.Parameters.Add("@usuario", DbType.String)
                                .Value = usuarioNuevo;

                            eliminar.ExecuteNonQuery();
                        }

                        // 2. Actualizar el usuario principal.
                        string actualizar = @"
                    UPDATE Usuarios
                    SET Usuario = @usuario,
                        Contrasena = @contrasena
                    WHERE ID = 1";

                        using (SQLiteCommand comando =
                               new SQLiteCommand(
                                   actualizar,
                                   conexion,
                                   transaccion))
                        {
                            comando.Parameters.Add("@usuario", DbType.String)
                                .Value = usuarioNuevo;

                            comando.Parameters.Add("@contrasena", DbType.String)
                                .Value = contrasenaNueva;

                            int filas = comando.ExecuteNonQuery();

                            if (filas == 0)
                            {
                                throw new Exception(
                                    "No existe el usuario con ID = 1."
                                );
                            }
                        }

                        transaccion.Commit();

                        MessageBox.Show(
                            "Usuario y contraseña actualizados correctamente.\n\n" +
                            "Los registros duplicados del usuario fueron eliminados.",
                            "Éxito",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        CargarPerfil();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al actualizar:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
        private void CargarPerfil()
        {
            {
                try
                {
                    using (SQLiteConnection conexion = Conexion.ObtenerConexion())
                    {
                        string consulta = @"
                SELECT Usuario, Contrasena
                FROM Usuarios
                WHERE ID = 1";

                        using (SQLiteCommand comando =
                               new SQLiteCommand(consulta, conexion))
                        {
                            using (SQLiteDataReader lector =
                                   comando.ExecuteReader())
                            {
                                if (lector.Read())
                                {
                                    textBox1.Text =
                                        lector["Usuario"].ToString();

                                    textBox2.Text =
                                        lector["Contrasena"].ToString();
                                }
                                else
                                {
                                    MessageBox.Show(
                                        "No se encontró el usuario con ID = 1.",
                                        "Aviso",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Warning
                                    );
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al cargar el perfil:\n\n" + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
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

        private void label4_Click(object sender, EventArgs e)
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
