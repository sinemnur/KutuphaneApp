using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using KutuphaneApp.Data.Entity;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneApp.Data.Repository;

    public class StockRepository(AppDbContext db)
    {
        public async Task<List<Stock>> GetAll()
        {
            return await db.Stocks.ToListAsync();
        }
        public async Task<Stock> GetById(int id)
        
        {
            return await db.Stocks.FindAsync(id);
        }
        public async Task Create(Stock stock)
        {
            await db.Stocks.AddAsync(stock);
            await db.SaveChangesAsync();
        }
        public async Task Update(Stock stock)
        {
            db.Stocks.Update(stock);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var stock = await db.Stocks.FindAsync(id);
            if (stock != null)
            {
                db.Stocks.Remove(stock);
                await db.SaveChangesAsync();
            }
        }
    }

