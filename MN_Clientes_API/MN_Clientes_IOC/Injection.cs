using Microsoft.Extensions.DependencyInjection;
using MN_Clientes_Application.Cliente.Interfaces;
using MN_Clientes_Application.Cliente.Services;
using MN_Clientes_Domain.Interfaces.Repository;
using MN_Clientes_Domain.Interfaces.Repository.Base;
using MN_Clientes_Infra.Data.Repository;
using MN_Clientes_Infra.Data.Repository.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_IOC
{
    public static class Injection
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            //Configuração do AutoMapper
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            //Repository
            services.AddScoped(typeof(IClienteBaseRepository<>), typeof(ClienteBaseRepository<>));
            services.AddScoped<IClienteRepository, ClienteRepository>();

            //Service
            services.AddScoped<IClienteService, ClienteService>();

            return services;
        }
    }
}
