using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using KutuphaneApp.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp.Data.Repository;

    public class ProductRepository(AppDbContext db)
    {
        public async Task<List<Product>> GetAll()
        {
            return await db.Products.ToListAsync();
        }
        public async Task<Product> GetById(int id)
        {
            return await db.Products.FindAsync(id);
        }
        public async Task Create(Product product)
        {
            await db.Products.AddAsync(product);
            await db.SaveChangesAsync();
        }
        public async Task Update(Product product)
        {
            db.Products.Update(product);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var product = await db.Products.FindAsync(id);
            if (product != null)
            {
                db.Products.Remove(product);
                await db.SaveChangesAsync();
            }
        }
    }

