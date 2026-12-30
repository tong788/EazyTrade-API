namespace EazyTrade.Dto
{
    public class StoreDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public int AccountId { get; set; }
        public virtual ICollection<CommodityDto> Commodities { get; set; } = new List<CommodityDto>();

        public virtual ICollection<StoreAccountDto> StoreAccounts { get; set; } = new List<StoreAccountDto>();
    }
}