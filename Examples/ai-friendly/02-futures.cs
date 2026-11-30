// 02-futures.cs
//
// Demonstrates: DeepCoin swap/futures - set leverage, place market order,
// retrieve the open position, close it by ID.
//
// Setup: dotnet add package DeepCoin.Net
// Substitute API_KEY / API_SECRET / API_PASS. The API key must have trading enabled.

using DeepCoin.Net;
using DeepCoin.Net.Clients;
using DeepCoin.Net.Enums;

using var client = new DeepCoinRestClient(options =>
{
    options.ApiCredentials = new DeepCoinCredentials("API_KEY", "API_SECRET", "API_PASS");
});

const string symbol = "ETH-USDT-SWAP";
const TradeMode tradeMode = TradeMode.Cross;
const PositionType positionType = PositionType.Split;

// Closing by ID closes the whole position. Start with no open position on this symbol.
var existingPositions = await client.ExchangeApi.Trading.GetPositionsAsync(SymbolType.Swap, symbol);
if (!existingPositions.Success)
{
    Console.WriteLine($"Failed to check existing positions: {existingPositions.Error}");
    return;
}

if (existingPositions.Data.Any(p => p.Size != 0))
{
    Console.WriteLine($"Use an account with no open {symbol} position for this example.");
    return;
}

// ---- 1. SET LEVERAGE ----
// DeepCoin swap/futures settings are selected through symbol, TradeMode, and PositionType.
var leverage = await client.ExchangeApi.Account.SetLeverageAsync(
    symbol,
    leverage: 5m,
    tradeMode: tradeMode,
    positionType: positionType);

if (!leverage.Success)
{
    Console.WriteLine($"Failed to set leverage: {leverage.Error}");
    return;
}

Console.WriteLine($"Leverage set to {leverage.Data.Leverage}x for {symbol}");

// ---- 2. PLACE MARKET ORDER (open long position) ----
// Use PositionSide.Long or PositionSide.Short for directional swap/futures orders.
// Swap order quantities are in contracts. Check the symbol's lot size before submitting.
var openOrder = await client.ExchangeApi.Trading.PlaceOrderAsync(
    symbol: symbol,
    side: OrderSide.Buy,
    orderType: OrderType.Market,
    quantity: 1m,
    tradeMode: tradeMode,
    positionSide: PositionSide.Long,
    positionType: positionType);

if (!openOrder.Success)
{
    Console.WriteLine($"Failed to open position: {openOrder.Error}");
    return;
}

Console.WriteLine($"Submitted opening order {openOrder.Data.OrderId}");

// ---- 3. GET CURRENT POSITION ----
var positions = await client.ExchangeApi.Trading.GetPositionsAsync(SymbolType.Swap, symbol);
if (!positions.Success)
{
    Console.WriteLine($"Failed to get positions: {positions.Error}");
    return;
}

var matchingPositions = positions.Data.Where(p =>
    p.Size != 0 && p.PositionSide == PositionSide.Long &&
    p.TradeMode == tradeMode && p.PositionType == positionType).ToArray();
if (matchingPositions.Length != 1 || string.IsNullOrEmpty(matchingPositions[0].PositionId))
{
    Console.WriteLine($"Could not identify one open long position. Check order {openOrder.Data.OrderId} and reconcile positions.");
    return;
}

var position = matchingPositions[0];
Console.WriteLine($"Position: {position.Size} {symbol} at avg {position.AveragePrice}");
Console.WriteLine($"Liquidation price: {position.LiquidationPrice}");
Console.WriteLine($"Position id: {position.PositionId}");

// ---- 4. CLOSE THE POSITION ----
var close = await client.ExchangeApi.Trading.ClosePositionsAsync(
    ProductGroup.USDTMargined, symbol, new[] { position.PositionId });

if (!close.Success)
{
    Console.WriteLine($"Failed to close position {position.PositionId}: {close.Error}");
    return;
}

foreach (var failure in close.Data.ErrorList)
    Console.WriteLine($"Close rejected for {failure.Symbol}: {failure.ErrorCode} {failure.ErrorMessage}");

if (close.Data.ErrorList.Length == 0)
    Console.WriteLine($"Close request accepted for position {position.PositionId}");

// Common variations:
//   Limit order:        orderType: OrderType.Limit, add price
//   Isolated margin:    tradeMode: TradeMode.Isolated
//   Short position:     side: OrderSide.Sell, positionSide: PositionSide.Short
//   TP/SL on order:     add tpTriggerPrice and/or slTriggerPrice to PlaceOrderAsync
//   Mark price:         client.ExchangeApi.ExchangeData.GetMarkPricesAsync(SymbolType.Swap, symbol: symbol)
