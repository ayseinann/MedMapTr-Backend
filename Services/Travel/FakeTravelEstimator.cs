namespace MedMapTr.Services.Travel;

public class FakeTravelEstimator : ITravelEstimator
{
    public Task<TravelEstimationResult> EstimateAsync(
        double originLat,
        double originLon,
        double destinationLat,
        double destinationLon,
        CancellationToken cancellationToken)
    {
        double distanceKm = Haversine(originLat, originLon, destinationLat, destinationLon);
        double travelTimeMinutes = distanceKm / 50 * 60;
        return Task.FromResult(new TravelEstimationResult(distanceKm, travelTimeMinutes, 1));
    }

    private static double Haversine(double lat1, double lon1, double lat2, double lon2)
    {
        double R = 6371;
        double dLat = DegreesToRadians(lat2 - lat1);
        double dLon = DegreesToRadians(lon2 - lon1);
        double a =
            Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
            Math.Cos(DegreesToRadians(lat1)) * Math.Cos(DegreesToRadians(lat2)) *
            Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
        double c = 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        return R * c;
    }

    private static double DegreesToRadians(double deg) => deg * (Math.PI / 180);
}
