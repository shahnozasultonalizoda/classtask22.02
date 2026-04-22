using System.ComponentModel.Design;
using Domain;
using Npgsql;

namespace Infrastructure;

public class ClientService :IClientService
{
    const string connectionstring = "Server=localhost;Database=CRUD;User Id=postgres;Password=america2025";

    public void AddClient(Client client)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = @$"insert into clients 
        (fullname,birthdate,email,phone,address,accountnumber,accounttype,balance,branch,createdat)
        values(@fullname,@birthdate,@email,@phone,@address,@accountnumber,@accounttype,@balance,@branch,@createdat)";
        var command = new NpgsqlCommand(sql, connection);

        command.Parameters.AddWithValue("@fullname" , client.FullName);
        command.Parameters.AddWithValue("@birthdate" , client.BirthDate);
        command.Parameters.AddWithValue("@email" , client.Email);
        command.Parameters.AddWithValue("@phone" , client.Phone);
        command.Parameters.AddWithValue("@address" , client.Address);
        command.Parameters.AddWithValue("@accountnumber" , client.AccountNumber);
        command.Parameters.AddWithValue("@accounttype" , client.AccountType);
        command.Parameters.AddWithValue("@balance" , client.Balance);
        command.Parameters.AddWithValue("@branch" , client.Branch);
        command.Parameters.AddWithValue("@createdat" , client.CreatedAt);
        

        var res = command.ExecuteNonQuery();
        if(res > 0)
        {
            System.Console.WriteLine("yes");
        }
        else
        {
            System.Console.WriteLine("no");
        }
    }

    public void DeleteClient(int id)
    {
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = "delete from clients where id = @id";
        var command = new NpgsqlCommand(sql , connection);

        command.Parameters.AddWithValue("@id" , id);
        var res = command.ExecuteNonQuery();
        if(res == 0)
        {
            System.Console.WriteLine("NO");
        }

        System.Console.WriteLine("Yes");
    }

    public List<Client> GetAllClients()
    {
        List<Client> clservice = new List<Client>();
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = "select * from clients";
        var command = new NpgsqlCommand(sql , connection);
        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var client = new Client
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                BirthDate = reader.GetDateTime(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Address = reader.GetString(5),
                AccountNumber = reader.GetString(6),
                AccountType = reader.GetString(7),
                Balance = reader.GetDecimal(8),
                Branch = reader.GetString(9),
                CreatedAt = reader.GetDateTime(10),
                UpdatedAt = reader.GetDateTime(11)
            };

            clservice.Add(client);
            
        }
        return clservice;
    }

    public Client GetClientById(int id)
    {
        Client clients = new Client();
        using var connection = new NpgsqlConnection(connectionstring);
        connection.Open();

        var sql = "select * from clients where id = @id";
        using var command = new NpgsqlCommand(sql , connection);
        command.Parameters.AddWithValue("@id" , id);
        var reader = command.ExecuteReader();
        if (reader.Read())
        {
            var clt = new Client
            {
                FullName = reader.GetString(1),
                BirthDate = reader.GetDateTime(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Address = reader.GetString(5),
                AccountNumber = reader.GetString(6),
                AccountType = reader.GetString(7),
                Balance = reader.GetDecimal(8),
                Branch = reader.GetString(9),
                CreatedAt = reader.GetDateTime(10),
                UpdatedAt = reader.GetDateTime(11)
            };

            clients = clt;
        }
         return clients;
    }


    public void UpdateClient(Client client)
    {
        using var conection = new NpgsqlConnection(connectionstring);
        conection.Open();

        var sql = @$"update clients set
         fullname = @fullname,
         birthdate =@birthdate,
         email =@email,
         phone =@phone,
         address =@address,
         accountnumber =@accountnumber,
         accounttype =@accounttype,
         balance =@balance,
         branch =@branch,
         createdat =@createdat,
         updatedat =@updatedat
         where id = @id";

         var command = new NpgsqlCommand(sql , conection);

         command.Parameters.AddWithValue("@fullname" , client.FullName);
        command.Parameters.AddWithValue("@birthdate" , client.BirthDate);
        command.Parameters.AddWithValue("@email" , client.Email);
        command.Parameters.AddWithValue("@phone" , client.Phone);
        command.Parameters.AddWithValue("@address" , client.Address);
        command.Parameters.AddWithValue("@accountnumber" , client.AccountNumber);
        command.Parameters.AddWithValue("@accounttype" , client.AccountType);
        command.Parameters.AddWithValue("@balance" , client.Balance);
        command.Parameters.AddWithValue("@branch" , client.Branch);
        command.Parameters.AddWithValue("@createdat" , client.CreatedAt);
        command.Parameters.AddWithValue("@updatedat" , client.UpdatedAt);
        command.Parameters.AddWithValue("@id" , client.Id);

        Console.WriteLine(command.ExecuteNonQuery());
    }

   
}
