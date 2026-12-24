using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Controllers;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public sealed class SubscriptionsControllerTests
{
    [Fact]
    public void PostWhitespaceReturnsBadRequest()
    {
        var controller = new SubscriptionsController(new InMemorySubscriptionStore());

        var result = controller.Add(new AddSubscriptionRequest { Url = "   " });

        Assert.IsType<BadRequestObjectResult>(result.Result);
    }

    [Fact]
    public void PostSubscriptionReturnsCreated()
    {
        var controller = new SubscriptionsController(new InMemorySubscriptionStore());

        var result = controller.Add(new AddSubscriptionRequest
        {
            Url = "https://example.com/feed"
        });

        var created = Assert.IsType<CreatedResult>(result.Result);
        var subscription = Assert.IsType<Subscription>(created.Value);
        Assert.Equal("https://example.com/feed", subscription.Url);
    }

    [Fact]
    public void GetAllReturnsEmptyListInitially()
    {
        var controller = new SubscriptionsController(new InMemorySubscriptionStore());

        var result = controller.GetAll();

        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var subscriptions = Assert.IsAssignableFrom<IReadOnlyList<Subscription>>(ok.Value);
        Assert.Empty(subscriptions);
    }
}
