namespace EazyTrade.Dto
{
    public class CommentDto
    {
        public int Id { get; set; }
        public string? Detail { get; set; }
        public int CommodityId { get; set; }
        public DateTime CreateAt { get; set; }
        public virtual AccountDto Account { get; set; } = null!;
        public virtual CommodityDto Commodity { get; set; } = null!;
    }
}
