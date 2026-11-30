// 03-websocket.cs
//
// Demonstrates: public WebSocket subscriptions, private user data stream,
// and proper subscription teardown.
//
// Setup: dotnet add package DeepCoin.Net
// Substitute API_KEY / API_SECRET / API_PASS for the private stream section.

using DeepCoin.Net;
using DeepCoin.Net.Clients;
using DeepCoin.Net.Enums;

using var socketClient = new DeepCoinSocketClient();
const string symbol = "ETH-USDT";

// Subscription methods return WebSocketResult<UpdateSubscription>.
// ---- 1. PUBLIC TICKER STREAM ----
var tickerSub = await socketClient.ExchangeApi.SubscribeToTickerUpdatesAsync(
    symbol,
    update =>
    {
        foreach (var ticker in update.Data)
            Console.WriteLine($"{ticker.Symbol}: {ticker.LastPrice}");
    });

if (!tickerSub.Success)
{
    Console.WriteLine($"Ticker subscribe failed: {tickerSub.Error}");
    return;
}

// ---- 2. PUBLIC TRADE STREAM ----
var tradeSub = await socketClient.ExchangeApi.SubscribeToTradeUpdatesAsync(
    symbol,
    update =>
    {
        foreach (var trade in update.Data)
            Console.WriteLine($"Trade {trade.Price} x {trade.Quantity}");
    });

if (!tradeSub.Success)
{
    await socketClient.UnsubscribeAsync(tickerSub.Data);
    Console.WriteLine($"Trade subscribe failed: {tradeSub.Error}");
    return;
}

// ---- 3. ONE-MINUTE KLINE STREAM ----
var klineSub = await socketClient.ExchangeApi.SubscribeToKlineUpdatesAsync(
    symbol,
    StreamKlineInterval.OneMinute,
    update =>
    {
        foreach (var kline in update.Data)
            Console.WriteLine($"Kline close: {kline.ClosePrice}");
    });

if (!klineSub.Success)
{
    await socketClient.UnsubscribeAsync(tickerSub.Data);
    await socketClient.UnsubscribeAsync(tradeSub.Data);
    Console.WriteLine($"Kline subscribe failed: {klineSub.Error}");
    return;
}

// ---- 4. ORDER BOOK STREAM ----
// The stream sends a snapshot followed by incremental updates. Use a maintained
// local order book to read the current best bid and ask.
var bookSub = await socketClient.ExchangeApi.SubscribeToOrderBookUpdatesAsync(
    symbol,
    update =>
    {
        Console.WriteLine($"Book {update.UpdateType}: {update.Data.Bids.Length} bids, {update.Data.Asks.Length} asks");
    });

if (!bookSub.Success)
{
    await socketClient.UnsubscribeAsync(tickerSub.Data);
    await socketClient.UnsubscribeAsync(tradeSub.Data);
    await socketClient.UnsubscribeAsync(klineSub.Data);
    Console.WriteLine($"Order book subscribe failed: {bookSub.Error}");
    return;
}

// ---- 5. PRIVATE USER DATA STREAM ----
// This overload obtains and renews its listen key from socket credentials.
using var privateSocketClient = new DeepCoinSocketClient(options =>
{
    options.ApiCredentials = new DeepCoinCredentials("API_KEY", "API_SECRET", "API_PASS");
});
var userSub = await privateSocketClient.ExchangeApi.SubscribeToUserDataUpdatesAsync(
    onOrderMessage: update => Console.WriteLine($"Order updates: {update.Data.Length}"),
    onBalanceMessage: update => Console.WriteLine($"Balance updates: {update.Data.Length}"),
    onPositionMessage: update => Console.WriteLine($"Position updates: {update.Data.Length}"));
if (userSub.Success)
{
    try
    {
        await Task.Delay(TimeSpan.FromSeconds(5));
    }
    finally
    {
        await privateSocketClient.UnsubscribeAsync(userSub.Data);
    }
}
else
{
    Console.WriteLine(userSub.Error);
}

Console.WriteLine("Press Enter to exit public subscriptions");
Console.ReadLine();

await socketClient.UnsubscribeAsync(tickerSub.Data);
await socketClient.UnsubscribeAsync(tradeSub.Data);
await socketClient.UnsubscribeAsync(klineSub.Data);
await socketClient.UnsubscribeAsync(bookSub.Data);

// Common variations:
//   Swap symbol streams:       use "ETH-USDT-SWAP"
//   Manual listen keys: use StartUserStreamAsync and KeepAliveUserStreamAsync with the explicit-key overload.
//   Local order book:          use DeepCoinSymbolOrderBook or IDeepCoinOrderBookFactory
