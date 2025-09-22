using Microsoft.EntityFrameworkCore;
using MovieBooking.Core.Entities;
using MovieBooking.Application.Interfaces;
using MovieBooking.Infrastructure.Data;

namespace MovieBooking.Infrastructure.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly MovieBookingDbContext context;
    public UserRepository(MovieBookingDbContext context)
    {
        this.context = context;
    }


    public async Task<User?> GetByEmailAsync(string email)
    {
        return await context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
    }

    public async Task AddAsync(User user)
    {
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
    }

    public void Update(User user)
    {
        context.Users.Update(user);
    }
}