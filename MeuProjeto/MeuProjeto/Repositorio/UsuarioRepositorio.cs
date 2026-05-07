using MeuProjeto.interfaces;
using MeuProjeto.Models;
using MySql.Data.MySqlClient;

namespace MeuProjeto.Repositorio
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        // Variável privada somente leitura para conexão
        private readonly string _connectionString;

 public UsuarioRepositorio(IConfiguration config)
 {
    _connectionString = config.GetConnectionString("Conexao");
    }
 public LoginViewModel Validar(string email, string senha)
   {
  using var conn = new MySqlConnection(_connectionString);
 conn.Open();

 var sql = "SELECT * FROM tb_Usuario WHERE Email = @email AND Senha = @senha";

  var cmd = new MySqlCommand(sql, conn);

  cmd.Parameters.AddWithValue("@email", email);
  cmd.Parameters.AddWithValue("@senha", senha);

    using var reader = cmd.ExecuteReader();
      if (reader.Read())
       {
       return new LoginViewModel
           {
             Id = Convert.ToInt32(reader["Id"]),
             Nome = reader["Nome"].ToString(),
             Email = reader["Email"].ToString(),
            Nivel = reader["Nivel"].ToString()
         };
       }
     return null;
    }
public void CriarConta(LoginViewModel usuario)
      {
         using var conn = new MySqlConnection(_connectionString);
  conn.Open();

  var sql = @"INSERT INTO tb_Usuario  (Nome, Email, Senha, Nivel) VALUES (@nome, @email, @senha, @nivel)";

      var cmd = new MySqlCommand(sql, conn);
     cmd.Parameters.AddWithValue("@nome", usuario.Nome);
   cmd.Parameters.AddWithValue("@email", usuario.Email);
    cmd.Parameters.AddWithValue("@senha", usuario.Senha);
    cmd.Parameters.AddWithValue("@nivel", usuario.Nivel);
       cmd.ExecuteNonQuery();
      }
    }
}