using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _3NLIDTS_ChristianGabbert_04_CSharp
{
    public partial class Form1 : Form
    {   
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            txtEdad.Clear();
            txtApellido.Clear();
            txtEstatura.Clear();
            txtNombre.Clear();
            txtTel.Clear();
            rbHombre.Checked = false;
            rbMujer.Checked = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string apellidos = txtApellido.Text;
            string Nombre = txtNombre.Text;
            string edad = txtEdad.Text;
            string telefono = txtTel.Text;
            string genero = "";
            if (rbHombre.Checked)
            {
                genero = "masculino";

            }
            else if (rbMujer.Checked)
            {
                genero = "femenino";
            }
            string datos = $"Nombre: {Nombre}\nApellidos: {apellidos}\nEdad: {edad}\nTelefono: {telefono}\nGenero: {genero}";
            string rutaArchivo = "C:\\Users\\alpha\\Downloads\\Archivos\\tet.txt";
            bool archivoExiste = File.Exists(rutaArchivo);
            using (StreamWriter escritor = new StreamWriter(rutaArchivo, true))
            {

                if (archivoExiste)
                {
                    escritor.WriteLine("Los datos se han agregado al archivo existente:");
                }
                escritor.WriteLine(datos);
            }
            MessageBox.Show("Los datos an sido guardados corectamente: \r\n" + datos, "informacion-actividad04",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
    }
}
