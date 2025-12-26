using MonteDariShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MonteDariShop.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<long> InsertAsync(User user);
        Task<bool> CheckUserExistance(long userId);
        void Remove(User user);
        void Update(User user);
        Task<ICollection <User>> SelectAllAsync();
        Task<User> SelectByIdAsync(long userId);
        Task<User> SelectByEmailAsync(string email);
        Task<User> SelectByUserNameAsync(string userName);
        Task SaveChangesAsync();
    }
}
