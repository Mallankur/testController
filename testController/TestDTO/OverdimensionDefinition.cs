namespace testController.TestDTO
{
    public class OverdimensionDefinition
    {
        public int Id { get; set; }
        public double LengthMoreThanCm { get; set; }
        public double WidthMoreThanCm { get; set; }
        public double HeightMoreThanCm { get; set; }
        public double? LengthMoreThanInch { get; set; }
        public double? WidthMoreThanInch { get; set; }
        public double? HeightMoreThanInch { get; set; }


    }
}
