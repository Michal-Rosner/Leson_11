namespace IBll
{
    public interface IJewelry
    {
        public Task<List<Dto.Jewelry>> SelectAllAsync();
    }
}
