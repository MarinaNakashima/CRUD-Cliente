using MN_Clientes_Domain.Entities;
using MN_Clientes_Domain.Interfaces.Repository;
using MN_Clientes_Infra.Data.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Infra.Data.Repository
{
    public class ClienteRepository : ClienteBaseRepository<Cliente>, IClienteRepository
    {
    }
}
