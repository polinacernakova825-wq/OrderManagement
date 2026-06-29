using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OrderManagement.Domain.DTOs;

namespace OrderManagement.Application.Services
{
    public interface IClientService
    {
        Task<PagedResult<ClientDto>> GetClientsAsync(int pageNumber, int pageSize, string? firstName, string? lastName, DateTime? birthDate);
        Task<ClientDto?> GetClientByIdAsync(int id);
        Task<ClientDto> CreateClientAsync(CreateClientDto clientDto);
        Task<ClientDto> UpdateClientAsync(UpdateClientDto clientDto);
        Task DeleteClientAsync(int id);
    }
}