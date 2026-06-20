using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using KutuphaneApp.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp.Data.Repository
{
    public class UserRepository(AppDbContext db)
    {
        public async Task<List<User>> GetAll()
        {
            return await db.Users.ToListAsync();
        }
        public async Task<User> GetById(int id)
        {
            return await db.Users.FindAsync(id);
        }
        public async Task Create(User user)
        {
            await db.Users.AddAsync(user);
            await db.SaveChangesAsync();
        }
        public async Task Update(User user)
        {
            db.Users.Update(user);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var user = await db.Users.FindAsync(id);
            if (user != null)
            {
                db.Users.Remove(user);
                await db.SaveChangesAsync();
            }
        }
    }
}
