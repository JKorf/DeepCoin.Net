using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using DeepCoin.Net.Clients;
using DeepCoin.Net.Enums;
using DeepCoin.Net.Objects.Models;
using DeepCoin.Net.Objects.Options;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using NUnit.Framework;
using System.Threading.Tasks;

namespace DeepCoin.Net.UnitTests
{
    [TestFixture]
    public class SocketSubscriptionTests
    {
        [Test]
        public async Task ValidateConcurrentSpotSubscriptions()
        {
            var logger = new LoggerFactory();
            logger.AddProvider(new TraceLoggerProvider());

            var client = new DeepCoinSocketClient(Options.Create(new DeepCoinSocketOptions
            {
                OutputOriginalData = true
            }), logger);

            var tester = new SocketSubscriptionValidator<DeepCoinSocketClient>(client, "Subscriptions/Exchange", "wss://stream.deepcoin.com/streamlet/trade/public/spot?platform=api&version=v2");
            await tester.ValidateConcurrentAsync<DeepCoinKline[]>(
                (client, handler) => client.ExchangeApi.SubscribeToKlineUpdatesAsync("ETH/USDT", StreamKlineInterval.OneMinute, handler),
                (client, handler) => client.ExchangeApi.SubscribeToKlineUpdatesAsync("ETH/USDT", StreamKlineInterval.FiveMinutes, handler),
                "Concurrent");
        }

        [Test]
        public async Task ValidateExchangeSubscriptions()
        {
            var loggerFactory = new LoggerFactory();
            loggerFactory.AddProvider(new TraceLoggerProvider());
            var client = new DeepCoinSocketClient(Options.Create(new Objects.Options.DeepCoinSocketOptions
            {
                OutputOriginalData = true,
                ApiCredentials = new DeepCoinCredentials("123", "456", "789")
            }), loggerFactory);
            var tester = new SocketSubscriptionValidator<DeepCoinSocketClient>(client, "Subscriptions/Exchange", "wss://stream.deepcoin.com");
            await tester.ValidateAsync<DeepCoinV2TickerData[]>((client, handler) => client.ExchangeApi.SubscribeToTickerUpdatesAsync("BTC-USDT-SWAP", handler), "Ticker", nestedJsonProperty: "d");
            await tester.ValidateAsync<DeepCoinV2OrderBookData>((client, handler) => client.ExchangeApi.SubscribeToOrderBookUpdatesAsync("BTC-USDT-SWAP", handler), "OrderBook", nestedJsonProperty: "d");            
            await tester.ValidateAsync<DeepCoinV2TradeData[]>((client, handler) => client.ExchangeApi.SubscribeToTradeUpdatesAsync("ETH/USDT", handler), "Trades", nestedJsonProperty: "d");
            await tester.ValidateAsync<DeepCoinKline[]>((client, handler) => client.ExchangeApi.SubscribeToKlineUpdatesAsync("ETH/USDT", StreamKlineInterval.OneMinute, handler), "Klines", nestedJsonProperty: "d");
            await tester.ValidateAsync<DeepCoinOrderUpdate[]>((client, handler) => client.ExchangeApi.SubscribeToUserDataUpdatesAsync("123", handler), "OrderUpdate", nestedJsonProperty: "result", skipUpdateValidation: true);
            await tester.ValidateAsync<DeepCoinBalanceUpdate[]>((client, handler) => client.ExchangeApi.SubscribeToUserDataUpdatesAsync("123", onBalanceMessage: handler), "BalanceUpdate", nestedJsonProperty: "result", skipUpdateValidation: true);
            await tester.ValidateAsync<DeepCoinPositionUpdate[]>((client, handler) => client.ExchangeApi.SubscribeToUserDataUpdatesAsync("123", onPositionMessage: handler), "PositionUpdate", nestedJsonProperty: "result", skipUpdateValidation: true);
            await tester.ValidateAsync<DeepCoinUserTradeUpdate[]>((client, handler) => client.ExchangeApi.SubscribeToUserDataUpdatesAsync("123", onUserTradeMessage: handler), "UserTradeUpdate", nestedJsonProperty: "result", skipUpdateValidation: true);
            await tester.ValidateAsync<DeepCoinAccountUpdate[]>((client, handler) => client.ExchangeApi.SubscribeToUserDataUpdatesAsync("123", onAccountMessage: handler), "AccountUpdate", nestedJsonProperty: "result", skipUpdateValidation: true);
            await tester.ValidateAsync<DeepCoinTriggerOrderUpdate[]>((client, handler) => client.ExchangeApi.SubscribeToUserDataUpdatesAsync("123", onTriggerOrderMessage: handler), "TriggerOrderUpdate", nestedJsonProperty: "result", skipUpdateValidation: true);
        }
    }
}
