namespace SwapfietsApi.Repositories;

public class BikeRepository
{
    public async Task<List<int>> GetBikeIdsAsync(CancellationToken cancellationToken = default)
    {
        await Task.Delay(10, cancellationToken);
        return Enumerable.Range(1, 25).ToList();
    }

    public async Task<string> GetBikeStatusAsync(int id, CancellationToken cancellationToken = default)
    {
        await Task.Delay(10, cancellationToken);
        return id % 3 == 0 ? "in_use" : "available";
    }

    public async Task<string> GetBikeTypeAsync(int id, CancellationToken cancellationToken = default)
    {
        await Task.Delay(10, cancellationToken);
        return id % 2 == 0 ? "electric" : "classic";
    }
}