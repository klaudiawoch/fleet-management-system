namespace Fleet.Abstractions
{
    public interface IDeliveryVan : IVehicle
    {
        float MaxVolumeCubicMeters { get; }
    }
}