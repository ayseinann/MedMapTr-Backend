using MedMapTr.Entities.Dtos;
using MedMapTr.Entities.Models;
using MedMapTr.Repositories;
using MedMapTr.Services.Travel;
using Microsoft.Extensions.Logging;

namespace MedMapTr.Services;

public class RecommendationService : IRecommendationService
{
    private readonly IRecommendationRepository _repo;
    private readonly ITravelMatrixEstimator _matrixEstimator;
    private readonly ITravelEstimator _fallbackEstimator;
    private readonly ILogger<RecommendationService> _logger;

    public RecommendationService(
        IRecommendationRepository repo,
        ITravelMatrixEstimator matrixEstimator,
        ITravelEstimator fallbackEstimator,
        ILogger<RecommendationService> logger)
    {
        _repo = repo;
        _matrixEstimator = matrixEstimator;
        _fallbackEstimator = fallbackEstimator;
        _logger = logger;
    }

    public async Task<RecommendationResponse> RecommendAsync(
        RecommendationRequest request,
        CancellationToken cancellationToken)
    {
        var hospitalIds = await _repo.GetHospitalIdsForSubDepartmentAsync(request.SubDepartmentId, cancellationToken);

        if (hospitalIds.Count == 0)
        {
            return new RecommendationResponse { Results = new List<RecommendationOptionDto>() };
        }

        var hospitals = await _repo.GetHospitalsByIdsAsync(hospitalIds, cancellationToken);

        var districtIds = hospitals.Select(h => h.DistrictId).Distinct().ToList();
        var districts = await _repo.GetDistrictsByIdsAsync(districtIds, cancellationToken);

        var cityIds = districts.Values.Select(d => d.CityId).Distinct().ToList();
        var cities = await _repo.GetCitiesByIdsAsync(cityIds, cancellationToken);

        var occupancies = await _repo.GetOccupanciesAsync(request.SubDepartmentId, hospitalIds, cancellationToken);

        var occupancyLookup = occupancies.ToDictionary(o => (o.HospitalId, o.SubDepartmentId), o => o.OccupancyRate);

        var candidateInfos = hospitals.Select(h =>
        {
            districts.TryGetValue(h.DistrictId, out var district);
            int? cityId = district?.CityId;
            cities.TryGetValue(cityId ?? 0, out var city);
            var hasOccupancy = occupancyLookup.TryGetValue((h.Id, request.SubDepartmentId), out var occRate);

            return new CandidateInfo
            {
                Hospital = h,
                District = district,
                City = city,
                Occupancy = hasOccupancy ? occRate : 1d
            };
        }).ToList();

        List<TravelEstimationResult> travelResults;
        try
        {
            var matrixResults = await _matrixEstimator.EstimateManyAsync(
                request.OriginLat,
                request.OriginLon,
                candidateInfos.Select(c => (c.Hospital.Lat, c.Hospital.Lon)).ToList(),
                cancellationToken);

            if (matrixResults.Count != candidateInfos.Count)
            {
                _logger.LogWarning("Travel results count mismatch. Expected {Expected}, got {Actual}. Falling back to simple estimator.", candidateInfos.Count, matrixResults.Count);
                travelResults = await FallbackEstimateAsync(request, candidateInfos, cancellationToken);
            }
            else
            {
                travelResults = matrixResults.ToList();
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Matrix estimation failed. Falling back to simple estimator.");
            travelResults = await FallbackEstimateAsync(request, candidateInfos, cancellationToken);
        }

        var scored = new List<(double Score, RecommendationOptionDto Option)>();

        for (int i = 0; i < candidateInfos.Count; i++)
        {
            var c = candidateInfos[i];
            var t = travelResults[i];

            double score = t.TravelTimeMinutes + (c.Occupancy * 40);

            scored.Add((score, new RecommendationOptionDto
            {
                HospitalId = c.Hospital.Id,
                HospitalName = c.Hospital.Name,
                Type = c.Hospital.Type,
                DistrictId = c.Hospital.DistrictId,
                DistrictName = c.District?.Name,
                CityName = c.City?.Name,
                Lat = c.Hospital.Lat,
                Lon = c.Hospital.Lon,
                DistanceKm = Math.Round(t.DistanceKm, 2),
                TravelTimeMinutes = Math.Round(t.TravelTimeMinutes, 1),
                OccupancyRate = Math.Round(c.Occupancy, 2)
            }));
        }

        var results = scored
            .OrderBy(x => x.Score)
            .Take(request.MaxResults ?? 3)
            .Select(x => x.Option)
            .ToList();

        return new RecommendationResponse { Results = results };
    }

    private async Task<List<TravelEstimationResult>> FallbackEstimateAsync(
        RecommendationRequest request,
        IReadOnlyList<CandidateInfo> candidates,
        CancellationToken cancellationToken)
    {
        var results = new List<TravelEstimationResult>(candidates.Count);
        foreach (var c in candidates)
        {
            try
            {
                var est = await _fallbackEstimator.EstimateAsync(
                    request.OriginLat,
                    request.OriginLon,
                    c.Hospital.Lat,
                    c.Hospital.Lon,
                    cancellationToken);
                results.Add(est);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Fallback travel estimate failed for hospital {HospitalId}", c.Hospital.Id);
                results.Add(new TravelEstimationResult(0, 9999, 1));
            }
        }
        return results;
    }

    private class CandidateInfo
    {
        public Hospital Hospital { get; set; } = default!;
        public District? District { get; set; }
        public City? City { get; set; }
        public double Occupancy { get; set; }
    }
}
