using Microsoft.Kiota.Abstractions.Authentication;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.ApeWisdom.OpenApiClient;
using Soenneker.ApeWisdom.OpenApiClient.Models;

using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(45));
using var adapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider());
var client = new ApeWisdomOpenApiClient(adapter);
var stocks = client.Filter["all-stocks"];
var first = await stocks.GetAsync(cancellationToken: deadline.Token);
Validate(first, 1);
if (first!.Pages > 1)
    Validate(await stocks.Page[2].GetAsync(cancellationToken: deadline.Token), 2);

static void Validate(RankingPage? page, int number)
{
    if (page?.CurrentPage != number || page.Pages is not > 0 || page.Results is not { Count: > 0 } ||
        page.Results.Any(row => string.IsNullOrWhiteSpace(row.Ticker) || row.Rank is not > 0 || row.Mentions is not >= 0))
        throw new InvalidDataException($"Unexpected ApeWisdom response for page {number}.");

    Console.WriteLine($"Verified {page.Results.Count} ticker rankings on page {number}.");
}
