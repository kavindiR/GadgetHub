namespace GadgetHub.Api.Models
{
    public class OptimalDistributorSelection
    {
        public string DistributorName { get; set; } = string.Empty;
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
        public decimal TotalPrice { get; set; }
        public int MaxDeliveryDays { get; set; }
        public int QuotationId { get; set; }
    }

    public class DistributorCombinationResult
    {
        public List<OptimalDistributorSelection> Selections { get; set; } = new List<OptimalDistributorSelection>();
        public decimal TotalPrice { get; set; }
        public int MaxDeliveryDays { get; set; }
        public bool IsBetterThanSingleDistributor { get; set; }
        public decimal SavingsAmount { get; set; }
    }
}
