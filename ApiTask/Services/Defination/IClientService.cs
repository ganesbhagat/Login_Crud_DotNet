using ApiTask.Models;

namespace ApiTask.Services.Defination
{
    public interface IClientService
    {
        Task<Client> AddClientAsync(Client client);
        Task<IEnumerable<Client>> GetClientsAsync(
            string? nameFilter = null,
            string? genderFilter = null,
            DateTime? dobFilter = null);
        Task<Client?> GetClientByIdAsync(int clientId);
    }
}
