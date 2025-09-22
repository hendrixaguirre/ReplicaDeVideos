using Monto.Dao;
using System;
using System.Windows.Forms;

namespace Monto
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double precio = double.Parse(tbPrecio.Text);
            lblMonto.Text = "Precio: " + precio + " Monto: " + Calculo.CalcularMonto(precio) + " Precio: " + precio;

        }

        private void btnCalcularRef_Click(object sender, EventArgs e)
        {
            double precio = double.Parse(tbPrecio.Text);
            lblMonto.Text =" Precio: " + precio+" Monto: " + Calculo.CalcularMonto(ref precio) + " Precio: " + precio;
        }
    }
}
