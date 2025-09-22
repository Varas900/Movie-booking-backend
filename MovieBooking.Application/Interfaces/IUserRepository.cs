using System.Threading.Tasks;
using MovieBooking.Core.Entities;

namespace MovieBooking.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task AddAsync(User user);
        // Add other required methods as needed
    }
}
