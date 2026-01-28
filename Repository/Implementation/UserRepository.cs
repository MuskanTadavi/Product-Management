using Microsoft.EntityFrameworkCore;
using Product_Management.Data;
using Product_Management.Model;
using Product_Management.Repository.Interface;

namespace Product_Management.Repository.Implementation
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;


        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(User user)
        {
            await _context.Users.AddAsync(user);
        }

        //public async Task<User?> GetByEmailAsync(string email)
        //{
        //    return await _context.Users
        //                 .FirstOrDefaultAsync(u => u.Email == email);
        //}
        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }


        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users
                         .FirstOrDefaultAsync(u => u.Id == id);
        }
        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}














