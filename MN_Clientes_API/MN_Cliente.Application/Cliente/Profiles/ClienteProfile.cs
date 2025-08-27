using AutoMapper;
using MN_Clientes_Domain.Dtos.ClienteDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Application.Cliente.Profiles
{
    public class ClienteProfile : Profile
    {
        public ClienteProfile()
        {
            CreateMap<ListarPorIDClienteDto, MN_Clientes_Domain.Entities.Cliente>();
            CreateMap<MN_Clientes_Domain.Entities.Cliente, ListarPorIDClienteDto>();

            CreateMap<AtualizarClienteDto, MN_Clientes_Domain.Entities.Cliente>();
            CreateMap<MN_Clientes_Domain.Entities.Cliente, AtualizarClienteDto>();

            CreateMap<CriarClienteDto, MN_Clientes_Domain.Entities.Cliente>();
            CreateMap<MN_Clientes_Domain.Entities.Cliente, CriarClienteDto>();

            CreateMap<ListarClienteDto, MN_Clientes_Domain.Entities.Cliente>();
            CreateMap<MN_Clientes_Domain.Entities.Cliente, ListarClienteDto>();
        }
    }
}
