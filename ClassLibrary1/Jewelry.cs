namespace Bll
{
    public class Jewelry:IBll.IJewelry
    {
        Dal.IDal.Idal_Jewelry j;
        public Jewelry(Dal.IDal.Idal_Jewelry j)
        {
            this.j = j;
        }
        public async Task<List<Dto.Jewelry>> SelectAllAsync()
        {
            var q1 = await j.SelectAllAsync();
            return converts.JewelryConverter.ToDtoJewelry(q1);
        }
    }
}
