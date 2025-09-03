using ApiTask.Dtos;
using ApiTask.Models;
using ApiTask.Repository.Defination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiTask.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClientsController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;

        public ClientsController(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllClients([FromQuery] string? name, [FromQuery] string? gender, [FromQuery] DateTime? dob,
                                                     [FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 10)
        {
            var clients = await _clientRepository.GetAllClientsAsync(name, gender, dob, pageNumber, pageSize);

            var dtoList = clients.Select(c => new ClientDto
            {
               
                Title = c.Title,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Gender = c.Gender,
                DateOfBirth = c.DateOfBirth,
                Addresses = c.Addresses?.Select(a => new AddressDto
                {
                  
                    AddressLine1 = a.AddressLine1,
                    Town = a.Town,
                    City = a.City,
                     PinCode = a.PinCode
                }).ToList() ?? new List<AddressDto>()
            });

            return Ok(dtoList);
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllClientss()
        {
            var clients = await _clientRepository.GetAllClientsAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClient(int id)
        {
            var client = await _clientRepository.GetClientByIdAsync(id);
            if (client == null)
                return NotFound(new { message = "Client not found" });

            return Ok(client);
        }


        [HttpPost]
        public async Task<IActionResult> AddClient([FromBody] ClientDto dto)
        {
            if (dto == null)
                return BadRequest(new { message = "Invalid client data" });

            var client = new Client
            {
                Title = dto.Title,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Gender = dto.Gender,
                DateOfBirth = dto.DateOfBirth,
                Addresses = dto.Addresses?.Select(a => new Address
                {
                    AddressLine1 = a.AddressLine1,
                    Town = a.Town,
                    City = a.City,
                    PinCode = a.PinCode
                }).ToList() ?? new List<Address>()
            };

            var created = await _clientRepository.AddClientAsync(client);
            return CreatedAtAction(nameof(GetClient), new { id = created.ClientId }, new
            {
                message = "Client added successfully",
                clientId = created.ClientId
            });
        }


    }
}
