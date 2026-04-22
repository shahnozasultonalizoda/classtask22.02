using Domain;

namespace Infrastructure;

public interface IClientService
{
    public void AddClient(Client client);
    public List<Client> GetAllClients();
    public Client GetClientById(int id);
    public void UpdateClient(Client client);
    public void DeleteClient(int id);
}
