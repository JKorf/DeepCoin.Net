using CryptoExchange.Net.Objects;
using DeepCoin.Net.Enums;
using DeepCoin.Net.Objects.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DeepCoin.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// DeepCoin Exchange exchange data endpoints. Exchange data includes market data (tickers, order books, etc) and system status.
    /// </summary>
    public interface IDeepCoinRestClientExchangeApiExchangeData
    {
        /// <summary>
        /// Get ticker price info
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getMarketTickers" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/tickers
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] Type of symbol</param>
        /// <param name="underlying">["<c>uly</c>"] Filter by underlying (swap only)</param>
        /// <param name="ct">Cancellation token</param>
        /// <returns></returns>
        Task<HttpResult<DeepCoinTicker[]>> GetTickersAsync(SymbolType symbolType, string? underlying = null, CancellationToken ct = default);

        /// <summary>
        /// Get symbols list
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getBaseInfo" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/instruments
        /// </para>
        /// </summary>
        /// <param name="type">["<c>instType</c>"] Symbol type</param>
        /// <param name="underlying">["<c>uly</c>"] Filter by underlying</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol name</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinSymbol[]>> GetSymbolsAsync(SymbolType type, string? underlying = null, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getKlineData" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/candles
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="interval">["<c>bar</c>"] Kline interval</param>
        /// <param name="endTime">["<c>after</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 300</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinKline[]>> GetKlinesAsync(string symbol, KlineInterval interval, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get index price kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getIndexKlineData" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/index-candles
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="interval">["<c>bar</c>"] Kline interval</param>
        /// <param name="endTime">["<c>after</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 300</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinKline[]>> GetIndexPriceKlinesAsync(string symbol, KlineInterval interval, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get mark price kline/candlestick data
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getMarkKlineData" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/mark-price-candles
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="interval">["<c>bar</c>"] Kline interval</param>
        /// <param name="endTime">["<c>after</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 300</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinKline[]>> GetMarkPriceKlinesAsync(string symbol, KlineInterval interval, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Get order book
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/marketBooks" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/books
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT`</param>
        /// <param name="depth">["<c>sz</c>"] Number of order book rows, max 400</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOrderBook>> GetOrderBookAsync(string symbol, int? depth = null, CancellationToken ct = default);

        /// <summary>
        /// Get funding rate
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/fundingRate" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/funding-rate
        /// </para>
        /// </summary>
        /// <param name="type">["<c>instType</c>"] Contract type</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinFundingRate[]>> GetFundingRateAsync(ProductGroup type, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get consolidated V2 funding rates and settlement schedules for one or all contracts.
        /// <para>
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/currentFundRate">Current funding rate API reference</a><br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/fundingRate">Current funding settlement schedule API reference</a><br />
        /// Endpoint:<br />
        /// GET /deepcoin/v2/market/funding-rate
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] Optional canonical instrument identifier, for example BTC-USDT-SWAP.</param>
        /// <param name="ct">Cancellation token.</param>
        Task<HttpResult<DeepCoinV2FundingRate[]>> GetFundingRatesAsync(string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get current funding rate estimates.
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/currentFundRate" /><br />
        /// </para>
        /// </summary>
        /// <param name="contractType">["<c>instType</c>"] USDT-margined or coin-margined contracts.</param>
        /// <param name="symbol">["<c>instId</c>"] Optional instrument identifier, for example BTCUSDT.</param>
        /// <param name="ct">Cancellation token.</param>
        Task<HttpResult<DeepCoinCurrentFundingRate[]>> GetCurrentFundingRatesAsync(ProductGroup contractType, string? symbol = null, CancellationToken ct = default);

        /// <summary>
        /// Get funding rate history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinTrade/fundingRateHistory" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/trade/fund-rate/history<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="page">["<c>page</c>"] Page number</param>
        /// <param name="pageSize">["<c>size</c>"] Number of items per page</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinFundingRateHistory[]>> GetFundingRateHistoryAsync(
            string symbol,
            int? page = null,
            int? pageSize = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get mark prices
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getMarkPrice" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/mark-price<br />
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] Symbol type</param>
        /// <param name="underlying">["<c>uly</c>"] Filter by underlying</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinMarkPrice[]>> GetMarkPricesAsync(
            SymbolType symbolType,
            string? underlying = null,
            string? symbol = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get open interest and volume
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/openInterestVolume" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/open-interest-volume<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="interval">["<c>bar</c>"] Interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 300</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinOpenInterest[]>> GetOpenInterestAndVolumeAsync(
            string symbol,
            DataInterval? interval = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get long short ratio
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/longShortRatio" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/long-short-ratio<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="interval">["<c>bar</c>"] Data interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 300</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinLongShortRatio[]>> GetLongShortRatioAsync(
            string symbol,
            DataInterval? interval = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get taker buy/sell volume
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/takerVolume" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/taker-volume<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="interval">["<c>bar</c>"] Data interval</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 300</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinTakerBuySellVolume[]>> GetTakerBuySellVolumeAsync(
            string symbol,
            DataInterval? interval = null,
            DateTime? startTime = null,
            DateTime? endTime = null,
            int? limit = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get margin/leverage tiers
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinMarket/getStepMargin" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/market/step-margin<br />
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETHUSDT`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinMarginTier[]>> GetMarginTiersAsync(
            string symbol,
            CancellationToken ct = default);
    }
}
