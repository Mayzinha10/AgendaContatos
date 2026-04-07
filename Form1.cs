using System;
using System.IO;
using System.Windows.Forms;

namespace AgendaContatos
{
    public partial class Form1 : Form
    {
        // Define o nome do arquivo onde os contatos serão salvos
        private string arquivoContatos = "contatos.txt";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CarregarContatos();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) || string.IsNullOrWhiteSpace(txtTelefone.Text))
            {
                MessageBox.Show("Por favor, preencha o Nome e o Telefone.");
                return;
            }

            string contatoFormatted = $"{txtNome.Text} - {txtTelefone.Text}";
            lstContatos.Items.Add(contatoFormatted);

            SalvarContatos();

            txtNome.Clear();
            txtTelefone.Clear();
            txtNome.Focus();
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            if (lstContatos.SelectedIndex != -1)
            {
                lstContatos.Items.RemoveAt(lstContatos.SelectedIndex);
                SalvarContatos();
            }
            else
            {
                MessageBox.Show("Selecione um contato para remover.");
            }
        }

        // --- MÉTODOS AUXILIARES PARA ARQUIVO ---

        private void SalvarContatos()
        {
            try
            {
                var linhas = new string[lstContatos.Items.Count];
                for (int i = 0; i < lstContatos.Items.Count; i++)
                {
                    linhas[i] = lstContatos.Items[i].ToString();
                }

                // Corrigido: Usando a variável arquivoContatos (string)
                File.WriteAllLines(arquivoContatos, linhas);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao salvar contatos: " + ex.Message);
            }
        }

        private void CarregarContatos()
        {
            try
            {
                // Corrigido: Usando a variável arquivoContatos
                if (File.Exists(arquivoContatos))
                {
                    string[] linhas = File.ReadAllLines(arquivoContatos);
                    lstContatos.Items.Clear();
                    foreach (string linha in linhas)
                    {
                        lstContatos.Items.Add(linha);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar contatos: " + ex.Message);
            }
        } // Chave que faltava aqui

        private void lstContatos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Espaço para implementar algo quando um item for selecionado
        }
    }
}