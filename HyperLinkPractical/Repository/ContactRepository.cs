using HyperLinkPractical.Data;
using HyperLinkPractical.Models;
using Microsoft.EntityFrameworkCore;

namespace HyperLinkPractical.Repository
{
    public interface IContactRepository
    {
        Task AddRangeAsync(IEnumerable<Contact> contacts);
        Task<List<Contact>> GetAllAsync();
    }

    public class ContactRepository : IContactRepository
    {
        private readonly ApplicationDbContext _db;
        public ContactRepository(ApplicationDbContext db)
        {
            _db = db;
        }

        public async Task AddRangeAsync(IEnumerable<Contact> contacts)
        {
            await _db.Contacts.AddRangeAsync(contacts);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Contact>> GetAllAsync()
        {
            return await _db.Contacts.ToListAsync();
        }
    }

}
