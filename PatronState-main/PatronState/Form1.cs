using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PatronState
{
    public partial class Form1 : Form
    {
        private ContextoMateria Materia;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblContexto.Text = "Hielito de fernet en estado solido";

            Materia = new ContextoMateria(new EstadoSolido());
            lblEstadoActual.Text = Materia.MostrarEstado();
            lblReflexionType.Text = Materia.Estado.GetType().ToString();
            pictureBox1.Image = Properties.Resources.Solido;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Materia.CambiarEstado();

            if (Materia.Estado is EstadoLiquido)
            {
                MessageBox.Show("El hielito se derrite y pasa a estado LÍQUIDO.");
                lblContexto.Text = "Hielito de fernet en estado LIQUIDO";
                lblEstadoActual.Text = Materia.MostrarEstado();
                pictureBox1.Image = Properties.Resources.Liquido;
                lblReflexionType.Text = Materia.Estado.GetType().ToString();

            }
            else if (Materia.Estado is EstadoGaseoso)
            {
                MessageBox.Show("Se olvidaron del hielito y del fernet. El hielito se evaporo y paso a estado GASEOSO.");
                lblContexto.Text = "Hielito de fernet en estado GASEOSO";
                lblEstadoActual.Text = Materia.MostrarEstado();
                pictureBox1.Image = Properties.Resources.Gaseoso;
                lblReflexionType.Text = Materia.Estado.GetType().ToString();
            }
            else
            {
                lblContexto.Text = "Hielito de fernet en estado solido";
                lblEstadoActual.Text = Materia.MostrarEstado();
                pictureBox1.Image = Properties.Resources.Solido;
                lblReflexionType.Text = Materia.Estado.GetType().ToString();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
