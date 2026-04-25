using AISemanticAgent.API.Entities;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.SemanticKernel;

namespace AISemanticAgent.API.Repositories;

public class ClienteRepository(string connectionString)
{
    [KernelFunction]
    public string CriarCliente(string nome, string email)
    {
        var query = """
                INSERT INTO CLIENTES(NOME, EMAIL)
                VALUES(@Nome, @Email)
            """;

        using (var connection = new SqlConnection(connectionString))
        {
            connection.Execute(query, new
            {
                @Nome = nome,
                @Email = email
            });
        }

        return "Cliente cadastrado com sucesso.";
    }

    [KernelFunction]
    public string ListarClientes()
    {
        var query = """
                SELECT ID, NOME, EMAIL FROM CLIENTES
                ORDER BY NOME
            """;

        using (var connection = new SqlConnection(connectionString))
        {
            var clientes = connection.Query<Cliente>(query).ToList();

            if (!clientes.Any())
                return "Nenhum cliente foi encontrado.";

            return string
                    .Join("\n", clientes.Select(
                            c => $"{c.Id} - ${c.Nome} - ${c.Email}"
                        ));
        }
    }

    [KernelFunction]
    public string BuscarCliente(string nome)
    {
        var query = """
                SELECT ID, NOME, EMAIL FROM CLIENTES
                WHERE NOME LIKE @Nome
                ORDER BY NOME 
            """;

        using (var connection = new SqlConnection(connectionString))
        {
            var clientes = connection.Query<Cliente>(query, new
            {
                @Nome = $"%{nome}%"
            }).ToList();

            if (!clientes.Any())
                return "Nenhum cliente foi encontrado.";

            return string
                    .Join("\n", clientes.Select(
                            c => $"{c.Id} - ${c.Nome} - ${c.Email}"
                        ));
        }
    }
}