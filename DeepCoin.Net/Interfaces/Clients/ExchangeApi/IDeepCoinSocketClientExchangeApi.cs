using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using DeepCoin.Net.Enums;
using DeepCoin.Net.Objects.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DeepCoin.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// DeepCoin Exchange streams
    /// </summary>
    public interface IDeepCoinSocketClientExchangeApi : ISocketApiClient<DeepCoinCredentials>, IDisposable
    {
        /// <summary>
        /// Subscribe to symbol/ticker updates for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/publicWS/latestMarketData" /><br />
        /// Endpoint:<br />
        /// public/ws (swap), public/spotws (spot)
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETH-USDT`</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(string symbol, Action<DataEvent<DeepCoinV2TickerData[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to live trade updates for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/publicWS/lastTransactions" /><br />
        /// Endpoint:<br />
        /// public/ws (swap), public/spotws (spot)
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETH-USDT`</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<DeepCoinV2TradeData[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to kline/candlestick updates for a symbol.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/publicWS/KLines" /><br />
        /// Endpoint:<br />
        /// public/ws (swap), public/spotws (spot)
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETH-USDT`</param>
        /// <param name="interval">The kline interval</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToKlineUpdatesAsync(string symbol, StreamKlineInterval interval, Action<DataEvent<DeepCoinKline[]>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to 25-level incremental order book updates
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/publicWS/25LevelIncrementalMarketData" /><br />
        /// Endpoint:<br />
        /// public/ws (swap), public/spotws (spot)
        /// </para>
        /// </summary>
        /// <param name="symbol">The symbol, for example `ETH-USDT`</param>
        /// <param name="onMessage">The event handler for the received data</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToOrderBookUpdatesAsync(string symbol, Action<DataEvent<DeepCoinV2OrderBookData>> onMessage, CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user data updates. Listen key is automatically obtained by the client and will be renewed as needed
        /// </summary>
        /// <param name="onOrderMessage">The event handler for order updates</param>
        /// <param name="onBalanceMessage">The event handler for balance updates</param>
        /// <param name="onPositionMessage">The event handler for position updates</param>
        /// <param name="onUserTradeMessage">The event handler for user trade updates</param>
        /// <param name="onAccountMessage">The event handler for account updates</param>
        /// <param name="onTriggerOrderMessage">The event handler for trigger order updates</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
            Action<DataEvent<DeepCoinOrderUpdate[]>>? onOrderMessage = null,
            Action<DataEvent<DeepCoinBalanceUpdate[]>>? onBalanceMessage = null,
            Action<DataEvent<DeepCoinPositionUpdate[]>>? onPositionMessage = null,
            Action<DataEvent<DeepCoinUserTradeUpdate[]>>? onUserTradeMessage = null,
            Action<DataEvent<DeepCoinAccountUpdate[]>>? onAccountMessage = null,
            Action<DataEvent<DeepCoinTriggerOrderUpdate[]>>? onTriggerOrderMessage = null,
            CancellationToken ct = default);

        /// <summary>
        /// Subscribe to user data updates
        /// </summary>
        /// <param name="listenKey">ListenKey as returned by <see cref="IDeepCoinRestClientExchangeApiAccount.StartUserStreamAsync(CancellationToken)">restClient.ExchangeApi.Account.StartUserStream</see></param>
        /// <param name="onOrderMessage">The event handler for order updates</param>
        /// <param name="onBalanceMessage">The event handler for balance updates</param>
        /// <param name="onPositionMessage">The event handler for position updates</param>
        /// <param name="onUserTradeMessage">The event handler for user trade updates</param>
        /// <param name="onAccountMessage">The event handler for account updates</param>
        /// <param name="onTriggerOrderMessage">The event handler for trigger order updates</param>
        /// <param name="ct">Cancellation token for closing this subscription</param>
        /// <returns>A stream subscription. This stream subscription can be used to be notified when the socket is disconnected/reconnected</returns>
        Task<WebSocketResult<UpdateSubscription>> SubscribeToUserDataUpdatesAsync(
            string listenKey,
            Action<DataEvent<DeepCoinOrderUpdate[]>>? onOrderMessage = null,
            Action<DataEvent<DeepCoinBalanceUpdate[]>>? onBalanceMessage = null,
            Action<DataEvent<DeepCoinPositionUpdate[]>>? onPositionMessage = null,
            Action<DataEvent<DeepCoinUserTradeUpdate[]>>? onUserTradeMessage = null,
            Action<DataEvent<DeepCoinAccountUpdate[]>>? onAccountMessage = null,
            Action<DataEvent<DeepCoinTriggerOrderUpdate[]>>? onTriggerOrderMessage = null,
            CancellationToken ct = default);

        /// <summary>
        /// [V1] Get the shared socket requests client. For new implementations prefer <see cref="SharedApi"/>
        /// </summary>
        public IDeepCoinSocketClientExchangeApiShared SharedClient { get; }
        /// <summary>
        /// [V2] Gets the aggregate Shared API interface. Shared APIs provide a common,
        /// exchange-independent contract for accessing functionality across different
        /// exchange client libraries.
        /// </summary>
        public IDeepCoinSocketClientExchangeSharedApi SharedApi { get; }
    }
}
