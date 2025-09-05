using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica_04.__IA_Formulario_de_registrocsharp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            // Utiliza un metodo auxiliar para limpiar los controles
            LimpiarControles();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar datos antes de procesar
            if (!ValidarEntradas())
            {
                return;
            }

            // Usar una clase o estructura para agrupar los datos
            var persona = new Persona
            {
                Nombre = tbNombre.Text,
                Apellidos = tbApellidos.Text,
                Edad = int.Parse(tbEdad.Text),
                Estatura = double.Parse(tbEstatura.Text),
                Telefono = tbTelefono.Text,
                Genero = rbHombre.Checked ? "Hombre" : "Mujer"
            };

            // Mostrar los datos en un formato claro
            string datosPersona = persona.ToString();
            MessageBox.Show(datosPersona, "Valores Registrados", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpiar los controles despues de guardar
            LimpiarControles();
        }

        /// <summary>
        /// Metodo auxiliar para limpiar los controles de entrada.
        /// </summary>
        private void LimpiarControles()
        {
            tbNombre.Clear();
            tbApellidos.Clear();
            tbEdad.Clear();
            tbEstatura.Clear();
            tbTelefono.Clear();
            rbMujer.Checked = false;
            rbHombre.Checked = false;
        }

        /// <summary>
        /// Valida que las entradas de texto no esten vacias.
        /// </summary>
        /// <returns>Verdadero si todas las entradas son validas, de lo contrario, falso.</returns>
        private bool ValidarEntradas()
        {
            if (string.IsNullOrWhiteSpace(tbNombre.Text) ||
                string.IsNullOrWhiteSpace(tbApellidos.Text) ||
                string.IsNullOrWhiteSpace(tbEdad.Text) ||
                string.IsNullOrWhiteSpace(tbEstatura.Text) ||
                string.IsNullOrWhiteSpace(tbTelefono.Text))
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Error de Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Agregar mas validaciones, como para campos numericos
            if (!int.TryParse(tbEdad.Text, out _))
            {
                MessageBox.Show("La edad debe ser un numero.", "Error de Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!double.TryParse(tbEstatura.Text, out _))
            {
                MessageBox.Show("La estatura debe ser un numero.", "Error de Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!rbHombre.Checked && !rbMujer.Checked)
            {
                MessageBox.Show("Por favor, seleccione un genero.", "Error de Validacion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        // Clase para representar los datos de una persona
        public class Persona
        {
            public string Nombre { get; set; }
            public string Apellidos { get; set; }
            public int Edad { get; set; }
            public double Estatura { get; set; }
            public string Telefono { get; set; }
            public string Genero { get; set; }

            // Sobreescribe ToString para un formato de salida mas limpio
            public override string ToString()
            {
                return $"Nombre: {Nombre}\r\n" +
                       $"Apellidos: {Apellidos}\r\n" +
                       $"Edad: {Edad}\r\n" +
                       $"Estatura: {Estatura}\r\n" +
                       $"Telefono: {Telefono}\r\n" +
                       $"Genero: {Genero}";
            }
        }
    }
}
