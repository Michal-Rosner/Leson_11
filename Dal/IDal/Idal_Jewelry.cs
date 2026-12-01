using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dal.IDal
{
    public interface Idal_Jewelry
    {
        public Task<List<models.Jewelry>> SelectAllAsync();
    }
}
