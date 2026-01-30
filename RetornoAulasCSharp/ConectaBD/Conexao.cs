using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace RetornoAulasCSharp.ConectaBD
{
    public class Conexao
    {
        protected string stringConexao = @"Server=.\BDSENAC;DATABASE=EscolaDB; User Id= senaclivre; Password= senaclivre;";

        public SqlConnection Conectar()
        {
            return new SqlConnection(stringConexao);
        }
    }
}
