using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using RetornoAulasCSharp.Model;
using RetornoAulasCSharp.ConectaBD;

namespace RetornoAulasCSharp.DAO
{
    public class AlunoDAO : Conexao
    {
        public void Adicionar(Aluno aluno)
        {
            using (var conn = Conectar())
            {
                string sql = "INSERT INTO Alunos (Nome, Email, Telefone) VALUES (@nome, @email, @telefone)";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@nome", aluno.Nome);
                cmd.Parameters.AddWithValue("@email", aluno.Email);
                cmd.Parameters.AddWithValue("@telefone", aluno.Telefone);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ListarTodos()
        {
          using (var conn = Conectar())
            {
                string sql = "SELECT * FROM Alunos";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        public void Atualizar(Aluno aluno)
        {
            using (var conn = Conectar())
            {
                string sql = "UPDATE Alunos SET Nome=@nome, Email=@email, Telefone=@telefone WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", aluno.Id); 
                cmd.Parameters.AddWithValue("@nome", aluno.Nome); 
                cmd.Parameters.AddWithValue("@email", aluno.Email); 
                cmd.Parameters.AddWithValue("@telefone", aluno.Telefone);
                
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Excluir(int id)
        {
            using (var conn = Conectar())
            {
                string sql = "DELETE FROM Alunos WHERE Id=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}


