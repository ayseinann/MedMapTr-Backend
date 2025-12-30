using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace MedMapTr.Services.Travel;

public class GoogleTravelMatrixEstimator : ITravelMatrixEstimator
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly ILogger<GoogleTravelMatrixEstimator> _logger;

    public GoogleTravelMatrixEstimator(
        HttpClient httpClient,
        IConfiguration config,
        ILogger<GoogleTravelMatrixEstimator> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _apiKey = config["GoogleMaps:ApiKey"]
            ?? throw new Exception("Google Maps API key missing!");
    }

    public async Task<IReadOnlyList<TravelEstimationResult>> EstimateManyAsync(
        double originLat,
        double originLon,
        IReadOnlyList<(double Lat, double Lon)> destinations,
        CancellationToken cancellationToken)
    {
        if (destinations.Count == 0)
            return Array.Empty<TravelEstimationResult>();

        const int batchSize = 25; // Google API allows max 25 destinations per origin.
        var results = new List<TravelEstimationResult>(destinations.Count);

        foreach (var batch in BatchDestinations(destinations, batchSize))
        {
            var batchResults = await EstimateBatchAsync(originLat, originLon, batch, cancellationToken);
            results.AddRange(batchResults);
        }

        return results;
    }

    private async Task<IReadOnlyList<TravelEstimationResult>> EstimateBatchAsync(
        double originLat,
        double originLon,
        IReadOnlyList<(double Lat, double Lon)> destinations,
        CancellationToken cancellationToken)
    {
        string origins = string.Format(
            CultureInfo.InvariantCulture,
            "{0},{1}",
            originLat,
            originLon);

        string destParam = string.Join("|",
            destinations.Select(d => string.Format(
                CultureInfo.InvariantCulture,
                "{0},{1}",
                d.Lat,
                d.Lon)));

        string url =
            $"https://maps.googleapis.com/maps/api/distancematrix/json?" +
            $"origins={origins}&destinations={destParam}" +
            $"&departure_time=now&key={_apiKey}";

        _logger.LogInformation(
            "Requesting Google Distance Matrix: origin={OriginLat},{OriginLon} destinations={DestinationCount} departure_time=now",
            originLat,
            originLon,
            destinations.Count);

        var response = await _httpClient.GetFromJsonAsync<GoogleDistanceMatrixResponse>(
            url, cancellationToken);

        if (response == null ||
            response.Rows == null ||
            response.Rows.Count == 0 ||
            response.Rows[0].Elements == null)
        {
            throw new Exception("Invalid Distance Matrix API response");
        }

        try
        {
            var responseJson = JsonSerializer.Serialize(response);
            _logger.LogInformation("Google Distance Matrix response: {Response}", responseJson);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to serialize Distance Matrix response for logging");
        }

        var row = response.Rows[0];
        var results = new List<TravelEstimationResult>(row.Elements.Count);

        for (int i = 0; i < row.Elements.Count; i++)
        {
            var elem = row.Elements[i];

            if (elem.Status != "OK")
            {
                results.Add(new TravelEstimationResult(0, 9999, 1)); // fallback
                continue;
            }

            double distanceKm = elem.Distance.Value / 1000.0;

            bool usedTraffic = elem.DurationInTraffic != null;
            double travelMin =
                (elem.DurationInTraffic?.Value ?? elem.Duration.Value) / 60.0;

            double baseSpeed = 55.0;
            double baseMinutes = (distanceKm / baseSpeed) * 60.0;

            double multiplier = travelMin / baseMinutes;
            multiplier = Math.Clamp(multiplier, 0.8, 2.0);

            results.Add(new TravelEstimationResult(distanceKm, travelMin, multiplier));

            _logger.LogInformation(
                "Travel estimation result {Index}: status={Status}, usedTraffic={UsedTraffic}, distanceKm={DistanceKm}, travelMin={TravelMin}, multiplier={Multiplier}",
                i,
                elem.Status,
                usedTraffic,
                distanceKm,
                travelMin,
                multiplier);
        }

        return results;
    }

    private static IEnumerable<IReadOnlyList<(double Lat, double Lon)>> BatchDestinations(
        IReadOnlyList<(double Lat, double Lon)> destinations,
        int batchSize)
    {
        for (int i = 0; i < destinations.Count; i += batchSize)
        {
            var batch = new List<(double Lat, double Lon)>(Math.Min(batchSize, destinations.Count - i));
            for (int j = i; j < destinations.Count && j < i + batchSize; j++)
            {
                batch.Add(destinations[j]);
            }

            yield return batch;
        }
    }

    private class GoogleDistanceMatrixResponse
    {
        public List<string> Origin_Addresses { get; set; } = new();
        public List<string> Destination_Addresses { get; set; } = new();
        public List<GoogleRow> Rows { get; set; } = new();
        public string Status { get; set; } = string.Empty;
    }

    private class GoogleRow
    {
        public List<GoogleElement> Elements { get; set; } = new();
    }

    private class GoogleElement
    {
        public GoogleValue Distance { get; set; } = new();
        public GoogleValue Duration { get; set; } = new();

        [JsonPropertyName("duration_in_traffic")]
        public GoogleValue DurationInTraffic { get; set; } = new();
        public string Status { get; set; } = string.Empty;
    }

    private class GoogleValue
    {
        public string Text { get; set; } = string.Empty;
        public int Value { get; set; }
    }
}
