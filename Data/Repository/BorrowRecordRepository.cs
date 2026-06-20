using KutuphaneApp.Data.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace KutuphaneApp.Data.Repository;

    public class BorrowRecordRepository(AppDbContext db)
    {
        public async Task<List<BorrowRecord>> GetAll()
        {
            return await db.BorrowRecords.ToListAsync();
        } 
        public async Task<BorrowRecord> GetById(int id)
        {
            return await db.BorrowRecords.FindAsync(id);
        }
        public async Task Create(BorrowRecord record)
        {
            await db.BorrowRecords.AddAsync(record);
            await db.SaveChangesAsync();
        }
        
        public async Task Delete(int id)
        {
            var record = await db.BorrowRecords.FindAsync(id);
            if (record != null)
            {
                db.BorrowRecords.Remove(record);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(BorrowRecord record)
        {
            db.BorrowRecords.Update(record);
            await db.SaveChangesAsync();
        }
}
 