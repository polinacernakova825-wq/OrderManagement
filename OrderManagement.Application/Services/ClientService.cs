using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using OrderManagement.Domain.DTOs;
using OrderManagement.Domain.Entities;
using OrderManagement.Infrastructure.Repositories;
using System.Linq.Expressions;

namespace OrderManagement.Application.Services
{
    public class ClientService : IClientService
    {
        private readonly IRepository<Client> _clientRepository;
        private readonly IMapper _mapper;

        public ClientService(IRepository<Client> clientRepository, IMapper mapper)
        {
            _clientRepository = clientRepository;
            _mapper = mapper;
        }

        public async Task<PagedResult<ClientDto>> GetClientsAsync(int pageNumber, int pageSize, string? firstName, string? lastName, DateTime? birthDate)
        {
            Expression<Func<Client, bool>>? filter = null;

            if (!string.IsNullOrEmpty(firstName) || !string.IsNullOrEmpty(lastName) || birthDate.HasValue)
            {
                filter = c =>
                    (string.IsNullOrEmpty(firstName) || c.FirstName.ToLower().Contains(firstName.ToLower())) &&
                    (string.IsNullOrEmpty(lastName) || c.LastName.ToLower().Contains(lastName.ToLower())) &&
                    (!birthDate.HasValue || c.BirthDate.Date == birthDate.Value.Date);
            }

            var pagedResult = await _clientRepository.GetPagedAsync(pageNumber, pageSize, filter);

            return new PagedResult<ClientDto>
            {
                PageNumber = pagedResult.PageNumber,
                PageSize = pagedResult.PageSize,
                TotalCount = pagedResult.TotalCount,
                TotalPages = pagedResult.TotalPages,
                Items = _mapper.Map<IEnumerable<ClientDto>>(pagedResult.Items)
            };
        }

        public async Task<ClientDto?> GetClientByIdAsync(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            return client != null ? _mapper.Map<ClientDto>(client) : null;
        }

        public async Task<ClientDto> CreateClientAsync(CreateClientDto clientDto)
        {
            var client = _mapper.Map<Client>(clientDto);
            await _clientRepository.AddAsync(client);
            await _clientRepository.SaveChangesAsync();
            return _mapper.Map<ClientDto>(client);
        }

        public async Task<ClientDto> UpdateClientAsync(UpdateClientDto clientDto)
        {
            var client = await _clientRepository.GetByIdAsync(clientDto.Id);
            if (client == null)
                throw new Exception($"Client with ID {clientDto.Id} not found");

            _mapper.Map(clientDto, client);
            _clientRepository.Update(client);
            await _clientRepository.SaveChangesAsync();
            return _mapper.Map<ClientDto>(client);
        }

        public async Task DeleteClientAsync(int id)
        {
            var client = await _clientRepository.GetByIdAsync(id);
            if (client == null)
                throw new Exception($"Client with ID {id} not found");

            _clientRepository.Delete(client);
            await _clientRepository.SaveChangesAsync();
        }
    }
}