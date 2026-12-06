using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Vendinhas.Models;
using Vendinhas.Services;
using System.ComponentModel.DataAnnotations;

namespace Vendinhas.Desktop
{
    public partial class CadastroDivida : Form
    {
        private int clienteId;
        public CadastroDivida()
        {
            InitializeComponent();
        }

        public CadastroDivida(int clienteId)
        {
            InitializeComponent();

            this.clienteId = clienteId;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Divida divida = new Divida();

            divida.ClientId = clienteId;
            divida.Valor = nudValor.Value;

            DividaService service = new DividaService();

            try
            {
                bool resultado = service.CadastrarDivida(divida);

                if (resultado)
                {
                    MessageBox.Show("Dívida cadastrada com sucesso!");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Este cliente ja possui uma dívida em aberto!");
                }
            }
            catch (ValidationException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
        }

        private void btnVoltar_click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}