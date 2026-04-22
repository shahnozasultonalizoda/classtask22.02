using Domain;
using Infrastructure;


var client1 = new ClientService();
while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Show clients");
    Console.WriteLine("2. Add client");
    Console.WriteLine("3. Update client");
    Console.WriteLine("4. Delete client");
    Console.WriteLine("5. Richest client");
    Console.WriteLine("6. Clients count");
    Console.WriteLine("7. Average balance");
    Console.WriteLine("8. Exit");

    Console.Write("\nYour choice: ");

    int choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            Show();
            break;

        case 2:
            Add();
            break;

        case 3:
            Update();
            break;

        case 4:
            Delete();
            break;


        case 8:
            Console.WriteLine("Bye");
            return;
    }
}

void Add()
{
    Console.Write("Full Name: ");
    string name = Console.ReadLine();

    Console.Write("Birth Date (yyyy-mm-dd): ");
    DateTime.TryParse(Console.ReadLine(), out DateTime birthDate);

    Console.Write("Email: ");
    string email = Console.ReadLine();

    Console.Write("Phone: ");
    string phone = Console.ReadLine();

    Console.Write("Address: ");
    string address = Console.ReadLine();

    Console.Write("Account Number: ");
    string acc = Console.ReadLine();

    Console.Write("Account Type: ");
    string type = Console.ReadLine();

    Console.Write("Balance: ");
    decimal.TryParse(Console.ReadLine(), out decimal balance);

    Console.Write("Branch: ");
    string branch = Console.ReadLine();

    var client = new Client
    {
        FullName = name,
        BirthDate = birthDate,
        Email = email,
        Phone = phone,
        Address = address,
        AccountNumber = acc,
        AccountType = type,
        Balance = balance,
        Branch = branch
    };

    client1.AddClient(client);
    Console.WriteLine("Client added!");
}

void Show()
{
    Console.WriteLine("ID\tName\tBalance");

    var clients = client1.GetAllClients();

    foreach (var c in clients)
    {
        Console.WriteLine($"{c.Id}\t{c.FullName}\t{c.Balance}");
    }
}

void Delete()
{
    Console.Write("Enter ID: ");
    int id = Convert.ToInt32(Console.ReadLine());

    client1.DeleteClient(id);
    Console.WriteLine("Deleted!");
}

void GetById()
{
    Console.Write("Enter ID: ");
    int id = Convert.ToInt32(Console.ReadLine());

    client1.GetClientById(id);
    
}

void Update()
{
    Console.Write("Enter ID: ");
    int id = Convert.ToInt32(Console.ReadLine());

    var client = client1.GetClientById(id);

    if (client == null)
    {
        Console.WriteLine("Client not found!");
        return;
    }

    Console.Write("New Name: ");
    client.FullName = Console.ReadLine();

    Console.Write("New Balance: ");
    decimal.TryParse(Console.ReadLine(), out decimal balance);
    client.Balance = balance;

    client1.UpdateClient(client);
    Console.WriteLine("Updated!");
}

