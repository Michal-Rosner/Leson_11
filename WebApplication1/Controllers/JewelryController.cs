using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class JewelryController: ControllerBase
    {
        IBll.IJewelry J;
        public JewelryController(IBll.IJewelry J)
        {
            this.J = J; 
        }
        [HttpGet]
        public async Task<List<Dto.Jewelry>> Getasync()
        { 
            return await J.SelectAllAsync();    
        }
    }
}
