using MN_Clientes_Domain.Entities.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Domain.Entities
{
    public class Cliente : BaseEntity
    {
        public Cliente()
        {
            CreateDate = DateTime.Now;
        }

        public string Nome { get; set; }
        public string CPF { get; set; }
        public string Email { get; set; }
        public string? Endereco { get; set; }

    }
}
