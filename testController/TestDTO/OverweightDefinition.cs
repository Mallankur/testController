namespace testController.TestDTO
{
    public class OverweightDefinition
    {
        public int Id { get; set; }
        public decimal WeightMoreThanKg { get; set; }
        public decimal? StandardToleranceFrom { get; set; }
        public decimal? StandardToleranceTo { get; set; }
        public decimal? WeightMoreThanLbs { get; set; }
    }
}
