using Microsoft.EntityFrameworkCore;
using VebProdavnicaUmetnickihSlika.Data;

namespace VebProdavnicaUmetnickihSlika.Models
{
    public class UserService
    {
        private readonly ApplicationDBContext _context;

        public UserService(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<bool> UserNameExistsAsync(string userName)
        {
            var existingCustomer = await _context.Customers.AnyAsync(c => c.UserName == userName);
            var existingAdmin = await _context.Admins.AnyAsync(a => a.UserName == userName);
            return existingCustomer || existingAdmin;
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            var existingCustomer = await _context.Customers.AnyAsync(c => c.Email == email);
            var existingAdmin = await _context.Admins.AnyAsync(a => a.Email == email);
            return existingCustomer || existingAdmin;
        }
    }

}
