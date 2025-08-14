using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UC12_Aula_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void menuSair_Click(object sender, EventArgs e)
        {
            // fechar esse formulario
            this.Close();
        }

        private void menuCliente_Click(object sender, EventArgs e)
        {
            //Cria uma variavel e chama o formulario que eu desejo (FormClientes) assim abrindo o formulario.
            Form telaCliente = new FormClientes();
            telaCliente.MdiParent = this;
            telaCliente.Show();
        }
    }
}
