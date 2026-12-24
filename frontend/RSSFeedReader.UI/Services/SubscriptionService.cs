using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<SubscriptionDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var subscriptions = await httpClient.GetFromJsonAsync<List<SubscriptionDto>>(
            "subscriptions",
            cancellationToken);

        return subscriptions ?? [];
    }

    public async Task AddAsync(string url, CancellationToken cancellationToken = default)
    {
        var response = await httpClient.PostAsJsonAsync(
            "subscriptions",
            new { url },
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var message = await response.Content.ReadAsStringAsync(cancellationToken);
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(message)
                    ? "The subscription could not be added."
                    : "The subscription could not be added.");
        }
    }
}

public sealed class SubscriptionDto
{
    public Guid Id { get; set; }

    public string Url { get; set; } = string.Empty;
}
