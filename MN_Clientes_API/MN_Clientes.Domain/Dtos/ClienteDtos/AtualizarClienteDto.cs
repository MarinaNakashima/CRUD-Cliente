using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Domain.Dtos.ClienteDtos
{
    public class AtualizarClienteDto : CriarClienteDto
    {
        public Guid Id { get; set; }
    }
}
