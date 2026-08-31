using Microsoft.AspNetCore.Mvc;
using SwapfietsApi.Repositories;

namespace SwapfietsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BikesController(BikeRepository bikeRepository) : ControllerBase
{
    /// <summary>
    /// Get all bikes from the database
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    public async Task<IActionResult> GetBikes()
    {
        var bikeIds = await bikeRepository.GetBikeIdsAsync();

        var bikes = new List<BikeDto>();

        foreach (var id in bikeIds)
        {
            // fetch status for each bike
            var status = await bikeRepository.GetBikeStatusAsync(id);

            // fetch type for each bike
            var type = await bikeRepository.GetBikeTypeAsync(id);

            bikes.Add(new BikeDto { Id = id, Status = status, Type = type });
        }

        return Ok(bikes);
    }
}

public record BikeDto
{
    public int Id { get; init; }
    public string Status { get; init; } = string.Empty;
    public string Type { get; init; } = string.Empty;
}
