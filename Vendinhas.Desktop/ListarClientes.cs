using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Vendinhas.Services;
using Vendinhas.Models;

namespace Vendinhas.Desktop
{
    public partial class ListarClientes : Form
    {
        private List<Cliente> clientes = new List<Cliente>();

        private int paginaAtual = 1;
        private const int itensPorPagina = 10;

        private TextBox txtBuscar;
        private Label lblBuscar;
        private Label lblPagina;
        private Button btnAnterior;
        private Button btnProximo;

        public ListarClientes()
        {
            InitializeComponent();

            CriarControles();

            CarregarClientes();
        }

        private void CriarControles()
        {
           
            lblBuscar = new Label();
            lblBuscar.Text = "Buscar cliente:";
            lblBuscar.Location = new System.Drawing.Point(23, 55);
            lblBuscar.Size = new System.Drawing.Size(100, 20);

            txtBuscar = new TextBox();
            txtBuscar.Location = new System.Drawing.Point(125, 51);
            txtBuscar.Size = new System.Drawing.Size(300, 25);
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            
            btnAnterior = new Button();
            btnAnterior.Text = "Anterior";
            btnAnterior.Location = new System.Drawing.Point(250, 400);
            btnAnterior.Size = new System.Drawing.Size(90, 30);
            btnAnterior.Click += btnAnterior_Click;

            
            lblPagina = new Label();
            lblPagina.Text = "Página 1 de 1";
            lblPagina.Location = new System.Drawing.Point(350, 407);
            lblPagina.Size = new System.Drawing.Size(100, 20);
            lblPagina.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

           
            btnProximo = new Button();
            btnProximo.Text = "Próximo";
            btnProximo.Location = new System.Drawing.Point(460, 400);
            btnProximo.Size = new System.Drawing.Size(90, 30);
            btnProximo.Click += btnProximo_Click;

            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnAnterior);
            Controls.Add(lblPagina);
            Controls.Add(btnProximo);

            
            dgvClientes.Size = new System.Drawing.Size(750, 285);
            dgvClientes.Location = new System.Drawing.Point(23, 97);

            
            btnEditar.Location = new System.Drawing.Point(567, 445);
            btnExcluir.Location = new System.Drawing.Point(673, 445);
            btnVoltar.Location = new System.Drawing.Point(23, 445);

            ClientSize = new System.Drawing.Size(800, 490);
        }

        private void CarregarClientes()
        {
            ClienteService service = new ClienteService();

            clientes = service.ListarClientes();

            paginaAtual = 1;

            ExibirClientes();
        }

        private void ExibirClientes()
        {
            string busca = txtBuscar.Text.Trim();

            var filtrados = clientes
                .Where(c => c.NomeCompleto != null &&
                    c.NomeCompleto.Contains(
                        busca,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

            int totalPaginas = Math.Max(
                1,
                (int)Math.Ceiling(
                    filtrados.Count / (double)itensPorPagina));

            if (paginaAtual > totalPaginas)
                paginaAtual = totalPaginas;

            var clientesPagina = filtrados
                .Skip((paginaAtual - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .ToList();

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = clientesPagina;

            if (dgvClientes.Columns.Contains("TotalDividas"))
            {
                dgvClientes.Columns["TotalDividas"].HeaderText =
                    "Total de Dívidas";

                dgvClientes.Columns["TotalDividas"]
                    .DefaultCellStyle.Format = "C2";
            }

            lblPagina.Text =
                $"Página {paginaAtual} de {totalPaginas}";

            btnAnterior.Enabled = paginaAtual > 1;
            btnProximo.Enabled = paginaAtual < totalPaginas;
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            paginaAtual = 1;
            ExibirClientes();
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            if (paginaAtual > 1)
            {
                paginaAtual--;
                ExibirClientes();
            }
        }

        private void btnProximo_Click(object sender, EventArgs e)
        {
            paginaAtual++;
            ExibirClientes();
        }

        private void btnNovo_Click(object sender, EventArgs e)
        {
            CadastroCliente cadastro = new CadastroCliente();

            cadastro.ShowDialog();

            CarregarClientes();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Selecione um cliente para editar!");
                return;
            }

            int id = Convert.ToInt32(
                dgvClientes.CurrentRow.Cells["Id"].Value);

            ClienteService service = new ClienteService();

            var cliente = service.BuscarCliente(id);

            if (cliente != null)
            {
                CadastroCliente cadastro =
                    new CadastroCliente(cliente);

                cadastro.ShowDialog();

                CarregarClientes();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dgvClientes.CurrentRow == null)
            {
                MessageBox.Show("Selecione um cliente para excluir!");
                return;
            }

            int id = Convert.ToInt32(
                dgvClientes.CurrentRow.Cells["Id"].Value);

            DialogResult resposta = MessageBox.Show(
                "Deseja realmente excluir um cliente?",
                "Confirmar exclusão",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            //ve se pode excluir ou nao
            if (resposta == DialogResult.Yes)
            {
                ClienteService service = new ClienteService();

                bool resultado = service.ExcluirCliente(id);

                if (resultado)
                {
                    MessageBox.Show("Cliente excluído com sucesso!");
                    CarregarClientes();
                }
                else
                {
                    MessageBox.Show(
                        "Não é possível excluir este cliente, pois existem dívidas vinculadas a ele.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        private void btnVoltar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvClientes_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
