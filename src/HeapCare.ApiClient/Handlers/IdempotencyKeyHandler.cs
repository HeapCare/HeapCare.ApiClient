namespace HeapCare.ApiClient.Handlers;

/// <summary>
/// Propagates an explicit <c>Idempotency-Key</c> header when provided via
/// <see cref="HttpRequestOptionsKey{TValue}"/> or generates a deterministic request
/// option key for safe mutating retries.
/// </summary>
public sealed class IdempotencyKeyHandler : DelegatingHandler
{
    public const string HeaderName = "Idempotency-Key";
    public static readonly HttpRequestOptionsKey<string> IdempotencyKeyOption = new("HeapCare.IdempotencyKey");

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request.Options.TryGetValue(IdempotencyKeyOption, out var key) &&
            !string.IsNullOrWhiteSpace(key))
        {
            request.Headers.Remove(HeaderName);
            request.Headers.TryAddWithoutValidation(HeaderName, key.Trim());
        }

        return base.SendAsync(request, cancellationToken);
    }
}
