using MN_Clientes_Domain.Entities.Base;
using MN_Clientes_Domain.Interfaces.Repository.Base;
using MN_Clientes_Infra.Data.Context;
using MN_Clientes_Infra.Data.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Infra.Data.Repository.Base
{
    public class ClienteBaseRepository<T> : IClienteBaseRepository<T> where T : BaseEntity
    {
        public async Task<IEnumerable<T>> GetAsync()
        {
            try
            {
                using (var context = new ClienteContext())
                {
                    return await context.Set<T>().ToListWithNoLockAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            try
            {
                using (var context = new ClienteContext())
                {
                    return await context.Set<T>().Where(w => w.Id == id).FirstOrDefaultWithNoLockAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<Guid> InsertAsync(T entity)
        {
            try
            {
                using (var context = new ClienteContext())
                {
                    entity.Id = Guid.NewGuid();
                    entity.CreateDate = DateTime.Now;

                    context.Set<T>().Add(entity);
                    await context.SaveChangesAsync();
                    return entity.Id;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<T> UpdateAsync(T entity)
        {
            try
            {
                using (var context = new ClienteContext())
                {
                    entity.UpdateDate = DateTime.Now;
                    context.Set<T>().Update(entity);
                    await context.SaveChangesAsync();
                    return entity;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            try
            {
                using (var context = new ClienteContext())
                {
                    var entity = await context.Set<T>().FindAsync(id);
                    if (entity == null)
                        return false;

                    context.Set<T>().Remove(entity);
                    await context.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
