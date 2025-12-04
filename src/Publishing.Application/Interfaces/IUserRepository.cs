using Publishing.Domain.Common.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Publishing.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id);
        Task<List<User>> GetAllAsync();
        Task AddAsync(User user);
    }
}
