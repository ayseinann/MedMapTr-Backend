using MedMapTr.Entities.Dtos;

namespace MedMapTr.Services;

public interface IRecommendationService
{
    Task<RecommendationResponse> RecommendAsync(RecommendationRequest request, CancellationToken cancellationToken);
}
