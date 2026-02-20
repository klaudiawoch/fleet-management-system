namespace Fleet.Abstractions
{
    public interface ICompanyCar : IVehicle
    {
        public int NumberOfSeats { get; init; }
    }
}