using Microsoft.EntityFrameworkCore;
using MN_Clientes_Domain.Entities;
using MN_Clientes_Domain.Entities.Base;
using MN_Clientes_Domain.Entities.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Infra.Data.Context
{
    public class ClienteContext : DbContext
    {
        public virtual DbSet<Cliente> Clientes { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var connectionString = BuildConfigurationModel.ConnectionString;
            optionsBuilder.UseSqlServer(new Base64Crypt().Decrypt(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigGenericEFCoreModelBuilder<Cliente>(modelBuilder);
        }

        private static void ConfigGenericEFCoreModelBuilder<T>(ModelBuilder modelBuilder) where T : BaseEntity
        {
            modelBuilder.Entity<T>()
                .Property(b => b.CreateDate)
                .HasDefaultValueSql("getdate()");

            modelBuilder.Entity<T>()
                 .Property(b => b.Id)
                 .ValueGeneratedOnAdd()
                 .HasDefaultValueSql("NEWID()");
        }
    }
}
