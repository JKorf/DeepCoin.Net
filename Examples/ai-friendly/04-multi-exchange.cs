// Demonstrates portable symbol, ticker, and order book capabilities through Shared API V2.
// Setup: dotnet add package DeepCoin.Net

using DeepCoin.Net.Clients;
using CryptoExchange.Net.SharedApis;

using var restClient = new DeepCoinRestClient();
IGetTickerRest ticker = restClient.ExchangeApi.SharedApi;
var symbol = new SharedSymbol(TradingMode.Spot, "ETH", "USDT");
await PrintTickerAsync(ticker, symbol);

IGetSpotSymbolsRest symbolsClient = restClient.ExchangeApi.SharedApi;
var symbols = await symbolsClient.GetSpotSymbolsAsync(new GetSymbolsRequest());
if (!symbols.Success)
{
    Console.WriteLine(symbols.Error);
    return;
}
foreach (var item in symbols.Data.Take(5))
    Console.WriteLine($"{item.Name}: {item.BaseAsset}/{item.QuoteAsset}");

using var socketClient = new DeepCoinSocketClient();
ISubscribeTickerSocket tickerSocket = socketClient.ExchangeApi.SharedApi;
var subscription = await tickerSocket.SubscribeToTickerUpdatesAsync(
    new SubscribeTickerRequest(symbol),
    update => Console.WriteLine(update.Data.LastPrice));
if (!subscription.Success)
{
    Console.WriteLine(subscription.Error);
    return;
}
try
{
    ISubscribeIncrementalOrderBookSocket orderBookSocket = socketClient.ExchangeApi.SharedApi;
    var bookSubscription = await orderBookSocket.SubscribeToIncrementalOrderBookUpdatesAsync(
        new SubscribeOrderBookRequest(symbol),
        update => Console.WriteLine($"Book {update.UpdateType}: {update.Data.Bids.Length} bids, {update.Data.Asks.Length} asks"));
    if (!bookSubscription.Success)
    {
        Console.WriteLine(bookSubscription.Error);
        return;
    }

    try
    {
        await Task.Delay(TimeSpan.FromSeconds(30));
    }
    finally
    {
        await socketClient.UnsubscribeAsync(bookSubscription.Data);
    }
}
finally
{
    await socketClient.UnsubscribeAsync(subscription.Data);
}

// Another exchange can supply IGetTickerRest without changing this function.
static async Task PrintTickerAsync(IGetTickerRest client, SharedSymbol symbol)
{
    var result = await client.GetTickerAsync(new GetTickerRequest(symbol));
    if (!result.Success)
    {
        Console.WriteLine(result.Error);
        return;
    }
    Console.WriteLine($"{result.Data.Symbol}: {result.Data.LastPrice}");
}
