namespace MedMapTr.Services.Travel;

public interface ITravelEstimator
{
    Task<TravelEstimationResult> EstimateAsync(
        double originLat,
        double originLon,
        double destinationLat,
        double destinationLon,
        CancellationToken cancellationToken);
}
