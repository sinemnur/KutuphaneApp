using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using KutuphaneApp.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp.Data.Repository;

    public class CategoryRepository(AppDbContext db)
    {
        public async Task<List<Category>> GetAll()
        {
            return await db.Categories.ToListAsync();
        }
        public async Task<Category> GetById(int id)
        {
            return await db.Categories.FindAsync(id);
        }
        public async Task Create(Category category)
        {
            await db.Categories.AddAsync(category);
            await db.SaveChangesAsync();
        }
        public async Task Update(Category category)
        {
            db.Categories.Update(category);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var category = await db.Categories.FindAsync(id);
            if (category != null)
            {
                db.Categories.Remove(category);
                await db.SaveChangesAsync();
            }
        }
    }
