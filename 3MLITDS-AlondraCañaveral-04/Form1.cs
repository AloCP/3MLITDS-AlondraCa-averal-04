using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3MLITDS_AlondraCañaveral_04
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnCancelar_Click(object sender, EventArgs e)
        {
            //Limpiar los cambios después de guardar
            txtNombre.Clear();
            txtApellido.Clear();
            txtEstatura.Clear();
            txtTelefono.Clear();
            txtEdad.Clear();
            rbMasculino.Checked = false;
            rbFemenino.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string Nombre = txtNombre.Text;
            string Apellido = txtApellido.Text;
            string Edad = txtEdad.Text;
            string Estatura = txtEstatura.Text;
            string Telefono = txtTelefono.Text;
            string Genero = "";
            if (rbMasculino.Checked)
            {
                Genero = "Hombre";
            }
            else if (rbFemenino.Checked)
            {
                Genero = "Mujer";
            }


            if (!string.IsNullOrEmpty(txtApellido.Text) && !string.IsNullOrEmpty(txtNombre.Text) && !string.IsNullOrEmpty(txtEdad.Text) && !string.IsNullOrEmpty(txtEstatura.Text) && !string.IsNullOrEmpty(txtTelefono.Text))
            {
                //Crear cadenas de datos

                string datos = $"Nombre :{Nombre}\r\nApellidos :{Apellido}\r\ntelefono: {Telefono}\r\nEdad:{Edad}\r\nEstatura:{Estatura}\r\nGenero{Genero}";



                string ruta = @"C:/Users/alond_jwif9c0/OneDrive/Practicas.txt";
                bool archivoExiste = File.Exists(ruta);
                using (StreamWriter writer = new StreamWriter(ruta, true))
                {
                    if (archivoExiste)
                    {
                        writer.WriteLine();
                    }
                    writer.WriteLine(datos);
                }
                MessageBox.Show(datos, "Informacion de registro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ingrese valores a los textBox", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
    }
}
    