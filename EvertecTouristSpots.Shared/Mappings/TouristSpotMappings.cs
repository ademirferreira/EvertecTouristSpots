using EvertecTouristSpots.Shared.Entities;
using EvertecTouristSpots.Shared.Request;
using EvertecTouristSpots.Shared.Response;

namespace EvertecTouristSpots.Shared.Mappings;

public static class TouristSpotMappings
{
    public static TouristSpotResponse ToResponse(this TouristSpot entity)
    {
        return new TouristSpotResponse
        {
            Name = entity.Name,
            Description = entity.Description,
            Location = entity.Location,
            City = entity.City,
            State = entity.State,
            CreatedAt = entity.CreatedAt
        };
    }

    public static TouristSpot ToEntity(this CreateTouristSpotRequest request)
    {
        return new TouristSpot
        {
            Name = request.Name,
            Description = request.Description,
            Location = request.Location,
            City = request.City,
            State = request.State
        };
    }
}
