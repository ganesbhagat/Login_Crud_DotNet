using ApiTask.Models;
using ApiTask.Repository.Defination;
using ApiTask.Services.Defination;

namespace ApiTask.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public async Task<Client> AddClientAsync(Client client)
        {
            // We can add business validation here if needed
            return await _clientRepository.AddClientAsync(client);
        }

        public async Task<IEnumerable<Client>> GetClientsAsync(
            string? nameFilter = null,
            string? genderFilter = null,
            DateTime? dobFilter = null)
        {
            return await _clientRepository.GetAllClientsAsync(nameFilter, genderFilter, dobFilter);
        }

        public async Task<Client?> GetClientByIdAsync(int clientId)
        {
            return await _clientRepository.GetClientByIdAsync(clientId);
        }
    }
}
