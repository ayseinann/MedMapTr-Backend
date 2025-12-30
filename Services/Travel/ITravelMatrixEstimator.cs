namespace MedMapTr.Services.Travel;

public interface ITravelMatrixEstimator
{
    Task<IReadOnlyList<TravelEstimationResult>> EstimateManyAsync(
        double originLat,
        double originLon,
        IReadOnlyList<(double Lat, double Lon)> destinations,
        CancellationToken cancellationToken);
}
