using Microsoft.EntityFrameworkCore;
using project_ecommers.Data;
using project_ecommers.Interface.IRepo;
using project_ecommers.Model;
using StructuresOfClassFunction.Interface.Repository;
using StructuresOfClassFunction.Models;

namespace project_ecommers.Repository
{
    public class UserRepository : IUserRepo
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<userModel?> GetByEmailAsync(string email)
        {
            try
            {
                
                return await _context.Users.FirstOrDefaultAsync(u => u.email == email);
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
           
        }

        public async Task<userModel?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Users.FindAsync(id);
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }

        public Task<Dictionary<int, string>> GetUsersByIdsAsync(IEnumerable<int> ids)
        {
            try
            {
                var users = _context.Users
                    .Where(u => ids.Contains(u.Id))
                    .ToDictionary(u => u.Id, u => u.name);
                return Task.FromResult(users);
            }
            catch (Exception e)
            {
                throw new NotImplementedException();
            }
        }
    }
}
