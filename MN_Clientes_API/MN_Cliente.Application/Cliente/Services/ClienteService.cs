using AutoMapper;
using MN_Clientes_Application.Cliente.Interfaces;
using MN_Clientes_Domain.Dtos.ClienteDtos;
using MN_Clientes_Domain.Interfaces.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Application.Cliente.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;
        private IMapper _mapper;

        public ClienteService(IMapper mapper,
                                        IClienteRepository repository)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<AtualizarClienteDto> AtualizarAsync(AtualizarClienteDto updateInfo)
        {
            var data = await _repository.GetByIdAsync(updateInfo.Id);

            if (data == null)
            {
                throw new ArgumentException("Dado não cadastrado");
            }
            var dataMap = _mapper.Map<MN_Clientes_Domain.Entities.Cliente>(updateInfo);

            dataMap.CreateDate = data.CreateDate;
            dataMap.UpdateDate = DateTime.Now;

            await _repository.UpdateAsync(dataMap);
            return _mapper.Map<AtualizarClienteDto>(dataMap);
        }

        public async Task<ListarPorIDClienteDto> BuscarPorId(Guid id)
        {
            var data = await _repository.GetByIdAsync(id);

            if (data == null)
            {
                throw new ArgumentException("Item não encontrado");
            }
            return _mapper.Map<ListarPorIDClienteDto>(data);
        }

        public async Task<IEnumerable<ListarClienteDto>> Listar()
        {
            var data = await _repository.GetAsync();

            if(data == null)
            {
                throw new ArgumentException("Item não encontrado");
            }
            return _mapper.Map<IEnumerable<ListarClienteDto>>(data);
        }

        public async Task<string> RegisterAsync(CriarClienteDto registerInfo)
        {
            var registro = _mapper.Map<MN_Clientes_Domain.Entities.Cliente>(registerInfo);
            var id = await _repository.InsertAsync(registro);

            return id.ToString();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var data = await _repository.GetByIdAsync(id);

            if (data == null)
                return false; // Cliente não encontrado

            await _repository.DeleteAsync(id);
            return true; // Cliente deletado com sucesso
        }


    }
}
