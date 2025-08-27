using MN_Clientes_Domain.Dtos.ClienteDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Application.Cliente.Interfaces
{
    public interface IClienteService
    {
        public Task<ListarPorIDClienteDto> BuscarPorId(Guid id);
        public Task<IEnumerable<ListarClienteDto>> Listar();
        public Task<string> RegisterAsync(CriarClienteDto registerInfo);
        public Task<AtualizarClienteDto> AtualizarAsync(AtualizarClienteDto updateInfo);
        public Task<bool> DeleteAsync(Guid id);
    }
}
