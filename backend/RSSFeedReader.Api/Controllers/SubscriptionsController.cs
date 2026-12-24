using Microsoft.AspNetCore.Mvc;
using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Controllers;

[ApiController]
[Route("api/subscriptions")]
public sealed class SubscriptionsController(ISubscriptionStore store) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<Subscription>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<Subscription>> GetAll()
    {
        return Ok(store.GetAll());
    }

    [HttpPost]
    [ProducesResponseType(typeof(Subscription), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Subscription> Add([FromBody] AddSubscriptionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Url))
        {
            return BadRequest(new { error = "A subscription URL is required." });
        }

        var subscription = store.Add(request.Url);
        return Created($"/api/subscriptions/{subscription.Id}", subscription);
    }
}
