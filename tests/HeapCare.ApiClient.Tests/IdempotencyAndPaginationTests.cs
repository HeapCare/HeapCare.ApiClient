using System.Net;
using HeapCare.ApiClient.Contracts;
using HeapCare.ApiClient.Handlers;
using Xunit;

namespace HeapCare.ApiClient.Tests;

public sealed class IdempotencyAndPaginationTests
{
    [Fact]
    public async Task IdempotencyKeyHandler_AttachesTrimmedHeaderWhenOptionProvided()
    {
        string? observedHeader = null;
        var handler = new IdempotencyKeyHandler
        {
            InnerHandler = new CaptureHandler(req =>
            {
                if (req.Headers.TryGetValues(IdempotencyKeyHandler.HeaderName, out var values))
                    observedHeader = values.SingleOrDefault();
            })
        };

        using var invoker = new HttpMessageInvoker(handler);
        using var request = new HttpRequestMessage(HttpMethod.Post, "https://api.heapcare.test/v1/orders");
        request.Options.Set(IdempotencyKeyHandler.IdempotencyKeyOption, "  idem-12345  ");

        var response = await invoker.SendAsync(request, CancellationToken.None);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("idem-12345", observedHeader);
    }

    [Fact]
    public void PagedResponse_CalculatesTotalPagesAndNavigationFlags()
    {
        var page1 = new PagedResponse<string>(["a", "b"], Page: 1, PageSize: 2, TotalCount: 5);
        Assert.Equal(3, page1.TotalPages);
        Assert.False(page1.HasPreviousPage);
        Assert.True(page1.HasNextPage);

        var page3 = new PagedResponse<string>(["e"], Page: 3, PageSize: 2, TotalCount: 5);
        Assert.True(page3.HasPreviousPage);
        Assert.False(page3.HasNextPage);
    }

    private sealed class CaptureHandler(Action<HttpRequestMessage> onSend) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            onSend(request);
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
        }
    }
}
