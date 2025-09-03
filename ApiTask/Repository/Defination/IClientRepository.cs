using ApiTask.Models;

namespace ApiTask.Repository.Defination
{
    public interface IClientRepository
    {
        Task<IEnumerable<Client>> GetAllClientsAsync(string? name = null, string? gender = null, DateTime? dob = null, int pageNumber = 1, int pageSize = 10);

        Task<Client?> GetClientByIdAsync(int id);
        Task<Client> AddClientAsync(Client client);
        Task<bool> UpdateClientAsync(int id, Client updatedClient);
        Task<bool> DeleteClientAsync(int id);
    }
}
