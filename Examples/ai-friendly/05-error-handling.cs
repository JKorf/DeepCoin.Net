// 05-error-handling.cs
//
// Demonstrates: HttpResult, WebSocketResult, and ExchangeCallResult patterns,
// retry logic, common error scenarios.
//
// Setup: dotnet add package DeepCoin.Net

using CryptoExchange.Net.Objects;
using DeepCoin.Net;
using DeepCoin.Net.Clients;
using DeepCoin.Net.Enums;

using var client = new DeepCoinRestClient(options =>
{
    options.ApiCredentials = new DeepCoinCredentials("API_KEY", "API_SECRET", "API_PASS");
});

// ---- 1. THE BASIC PATTERN ----
// REST methods return HttpResult<T> or HttpResult.
// WebSocket subscriptions return WebSocketResult<UpdateSubscription>.
// Some SharedApis symbol helper methods return ExchangeCallResult<T>.
// .Success is true/false. .Data is the payload, only valid when .Success is true.
// .Error contains structured error info when .Success is false.
// .Error.IsTransient hints if a retry might succeed.

var result = await client.ExchangeApi.ExchangeData.GetTickersAsync(SymbolType.Spot);

if (result.Success)
{
    var ticker = result.Data.FirstOrDefault(x => x.Symbol == "ETH-USDT");
    Console.WriteLine($"Price: {ticker?.LastPrice}");
}
else
{
    Console.WriteLine($"Code:      {result.Error?.Code}");
    Console.WriteLine($"Message:   {result.Error?.Message}");
    Console.WriteLine($"Type:      {result.Error?.ErrorType}");
    Console.WriteLine($"Transient: {result.Error?.IsTransient}");
}

// ---- 2. SIMPLE RETRY WITH BACKOFF ----
// For public reads only: retry transient failures with a bounded attempt count.
// Do not use this helper to retry account-changing submissions.
// Do not retry validation errors, bad credentials, or insufficient balance.

async Task<HttpResult<T>> WithRetry<T>(Func<Task<HttpResult<T>>> call)
{
    const int maxAttempts = 3;
    for (var attempt = 1; ; attempt++)
    {
        var response = await call();
        if (response.Success || response.Error?.IsTransient != true || attempt == maxAttempts)
            return response;

        await Task.Delay(TimeSpan.FromMilliseconds(250 * Math.Pow(2, attempt - 1)));
    }
}

var tickers = await WithRetry(
    () => client.ExchangeApi.ExchangeData.GetTickersAsync(SymbolType.Spot));

if (tickers.Success)
    Console.WriteLine($"Retry helper returned {tickers.Data.Length} spot tickers");

// ---- 3. COMMON DEEPCOIN ERROR SCENARIOS ----
//
// Authentication or signature error:
//   API key, secret, passphrase, permissions, environment, or timestamp/signature
//   setup is wrong. Permanent until configuration changes; do not retry indefinitely.
//
// Rate limit / temporary service errors:
//   Usually transient. Retry with backoff when Error.IsTransient is true and keep
//   clients reused so client-side rate limiting has a chance to work.
//
// Invalid symbol or unsupported market:
//   Permanent for that request. Native DeepCoin methods use "ETH-USDT" for spot
//   and "ETH-USDT-SWAP" for swaps/futures. Use GetSymbolsAsync before placing
//   orders or when accepting user-supplied symbols.
//
// Invalid order quantity / price:
//   Permanent until the caller adjusts order size, price, order type, or mode.
//   Query symbol metadata and validate with the fields DeepCoin exposes instead
//   of using ad hoc string truncation.
//
// Insufficient balance:
//   Permanent for that account state. Surface to the caller.
//
// Order not found:
//   May be expected if the order already filled, was canceled, or the wrong
//   symbol/account mode was used.

// ---- 4. ORDER PLACEMENT AND SUBMISSION RECOVERY ----
var symbols = await client.ExchangeApi.ExchangeData.GetSymbolsAsync(SymbolType.Spot, symbol: "ETH-USDT");
if (!symbols.Success)
{
    Console.WriteLine($"Cannot fetch symbol info: {symbols.Error}");
    return;
}

var ethusdt = symbols.Data.FirstOrDefault(s => s.Symbol == "ETH-USDT");
if (ethusdt == null)
{
    Console.WriteLine("ETH-USDT is not available on DeepCoin spot.");
    return;
}

decimal rawQuantity = 0.01m;
decimal rawPrice = 2000m;

if (ethusdt.Status != SymbolStatus.Live ||
    ethusdt.TickSize <= 0 || rawPrice <= 0 || rawPrice % ethusdt.TickSize != 0 ||
    ethusdt.LotSize <= 0 || rawQuantity < ethusdt.MinQuantity || rawQuantity % ethusdt.LotSize != 0 ||
    (ethusdt.MaxLimitQuantity > 0 && rawQuantity > ethusdt.MaxLimitQuantity))
{
    Console.WriteLine("Order price or quantity does not meet the current ETH-USDT symbol rules, or trading is unavailable.");
    return;
}

var clientOrderId = Guid.NewGuid().ToString("N")[..20];
Console.WriteLine($"Submitting order with client ID {clientOrderId}");
var order = await client.ExchangeApi.Trading.PlaceOrderAsync(
    symbol: "ETH-USDT",
    side: OrderSide.Buy,
    orderType: OrderType.Limit,
    quantity: rawQuantity,
    price: rawPrice,
    tradeMode: TradeMode.Spot,
    clientOrderId: clientOrderId);

if (order.Success)
{
    Console.WriteLine($"Placed order {order.Data.OrderId} (client ID {clientOrderId})");
}
else
{
    Console.WriteLine($"Order submission failed (client ID {clientOrderId}): {order.Error}");
    if (order.Error?.IsTransient == true)
    {
        var lookup = await client.ExchangeApi.Trading.GetOrderAsync("ETH-USDT", clientOrderId: clientOrderId);
        if (lookup.Success)
            Console.WriteLine($"Found order {lookup.Data.OrderId}: {lookup.Data.Status}");
        else
            Console.WriteLine($"Submission outcome is still unknown. Lookup failed: {lookup.Error}");
    }
}

// ---- 5. EXCEPTIONS VS ERROR RESULTS ----
// DeepCoin.Net returns exchange, rate limit, and network errors via result.Error.
// Exceptions are generally for misconfiguration, disposal, cancellation, or
// programmer errors. Pass CancellationToken with `ct:` when requests need to be cancelable.

// Common variations:
//   With CancellationToken:    pass `ct: cancellationToken` to any method
//   With timeout per request:  options.RequestTimeout = TimeSpan.FromSeconds(10);
//   Polly integration:         use IsTransient for bounded read retries; reconcile writes first
