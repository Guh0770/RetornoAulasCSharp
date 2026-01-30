using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RetornoAulasCSharp.DAO;
using RetornoAulasCSharp.Model;

namespace RetornoAulasCSharp
{
    public partial class Form1 : Form
    {
        AlunoDAO alunoDAO = new AlunoDAO();
        public Form1()
        {
            InitializeComponent();
            AtualizarGrid();
        }

        private void AtualizarGrid()
        {
            dataGridView1.DataSource = alunoDAO.ListarTodos();
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Aluno aluno = new Aluno();

            aluno.Nome = txtNome.Text;
            aluno.Email = txtEmail.Text;
            aluno.Telefone = txtTelefone.Text;

            if (string.IsNullOrEmpty(txtId.Text) )
            {
                alunoDAO.Adicionar( aluno );
                MessageBox.Show("Aluno cadastrado com sucesso!");
            }
            else
            {
                aluno.Id = int.Parse(txtId.Text);
                alunoDAO.Atualizar( aluno );
                MessageBox.Show("Aluno atualizado com sucesso!");
            }

            AtualizarGrid();
            LimparCampos();
        }

        private void LimparCampos()
        {
            txtNome.Clear();
            txtEmail.Clear();
            txtTelefone.Clear();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparCampos();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtId.Text = dataGridView1.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                txtNome.Text = dataGridView1.Rows[e.RowIndex].Cells["Nome"].Value.ToString();
                txtEmail.Text = dataGridView1.Rows[e.RowIndex].Cells["Email"].Value.ToString();
                txtTelefone.Text = dataGridView1.Rows[e.RowIndex].Cells["Telefone"].Value.ToString();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtId.Text))
            {
                int id = int.Parse(txtId.Text);
                alunoDAO.Excluir(id);

                MessageBox.Show("Aluno excluído!");
                AtualizarGrid();
                LimparCampos();
            }
            else
            {
                MessageBox.Show("Selecione um aluno para excluir");
            }
        }
    }
}
