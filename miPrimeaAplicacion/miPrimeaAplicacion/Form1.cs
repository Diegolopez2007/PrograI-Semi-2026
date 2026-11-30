using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace miPrimeaAplicacion
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // --- MÉTODOS REQUERIDOS POR EL DISEÑADOR (NO BORRAR) ---

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void lblDireccionAlumno_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void grpDatos_Enter(object sender, EventArgs e)
        {
        }

        // --- NAVEGACIÓN ---

        private void btnAnteriorAlumno_Click(object sender, EventArgs e)
        {
        }

        // --- LÓGICA DE CONTROL ---

        private void activarDesactivarCtrls(bool estado)
        {
            // Lógica para activar o desactivar controles
        }

        // --- BOTONES DE EDICIÓN ---

        private void btnAgregarAlumno_Click_1(object sender, EventArgs e)
        {
            if (btnAgregarAlumno.Text == "Agregar")
            {
                activarDesactivarCtrls(true);
                btnAgregarAlumno.Text = "Guardar";
                btnModificarAlumno.Text = "Cancelar";
            }
            else // Guardar
            {
                activarDesactivarCtrls(false);
                btnAgregarAlumno.Text = "Agregar";
                btnModificarAlumno.Text = "Modificar";
            }
        }

        private void btnModificarAlumno_Click_1(object sender, EventArgs e)
        {
            if (btnModificarAlumno.Text == "Modificar")
            {
                activarDesactivarCtrls(true);
                btnAgregarAlumno.Text = "Guardar";
                btnModificarAlumno.Text = "Cancelar";
            }
            else // Cancelar / Guardar
            {
                activarDesactivarCtrls(false);
                btnAgregarAlumno.Text = "Agregar";
                btnModificarAlumno.Text = "Modificar";
            }
        }

        private void btnUltimo_Click(object sender, EventArgs e)
        {

        }

        private void btnSiguiente_Click(object sender, EventArgs e)
        {
            posicion 
        }
    }
}