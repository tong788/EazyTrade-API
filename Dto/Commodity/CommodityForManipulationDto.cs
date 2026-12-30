namespace EazyTrade.Dto
{
    public class CommodityForManipulationDto
    {
        public string Name { get; set; } = null!;

        public DateTime? PublishDate { get; set; }
        public DateTime? CancelDate { get; set; }
        public int? Price { get; set; }
        public string Code { get; set; } = null!;
        public int StoreId { get; set; }

    }
}