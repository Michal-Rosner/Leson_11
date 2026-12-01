using Dal.models;

using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal
{
    public class Jewerly:IDal.Idal_Jewelry
    {
        models.JewelryShopMContext db;

        
        public Jewerly(models.JewelryShopMContext db)
        {
            this.db = db;
        }

        public async Task<List<Jewelry>> SelectAllAsync()
        {
            throw new NotImplementedException();

            return await db.Jewelries.Include(o=>o.CategoryCodeNavigation).ToListAsync();
        }
    }
}
