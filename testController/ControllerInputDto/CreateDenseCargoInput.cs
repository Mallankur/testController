namespace testController.ControllerInputDto
{
    public class CreateDenseCargoInput 
    {
        // Metric units
        public double WeightMoreThanKgsPerCbm { get; set; }
        // Imperial units
        public double WeightMoreThanLbsPerCft { get; set; }
    }
}
