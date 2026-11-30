using CryptoExchange.Net.SharedApis;
using DeepCoin.Net.Interfaces.Clients.ExchangeApi;

namespace DeepCoin.Net.Clients.ExchangeApi
{
    internal partial class DeepCoinRestClientExchangeSharedApi :
        SharedApiBase,
        IDeepCoinRestClientExchangeApiShared,
        IDeepCoinRestClientExchangeSharedApi
    {
        private readonly DeepCoinRestClientExchangeApi _api;

        private const string _topicSpotId = "DeepCoinSpot";
        private const string _topicFuturesId = "DeepCoinFutures";
        private const string _exchangeName = "DeepCoin";

        public override SharedClientInfo Discover() => SharedUtils.GetClientInfo(DeepCoinExchange.Metadata, this);

        public DeepCoinRestClientExchangeSharedApi(DeepCoinRestClientExchangeApi api)
            : base(
                  SharedTransport.Rest,
                  api,
                  [TradingMode.Spot, TradingMode.PerpetualLinear, TradingMode.PerpetualInverse],
                  () => api.Authenticated,
                  api.FormatSymbol)
        {
            _api = api;

            SetCapabilities(
                GetBalancesOptions,
                GetDepositHistoryOptions,
                GetKlinesOptions,
                GetOrderBookOptions,
                GetWithdrawalHistoryOptions,
                GetTickerOptions,
                GetAllTickersOptions,
                GetBookTickerOptions,
                GetSpotSymbolsOptions,
                PlaceSpotOrderOptions,
                GetSpotOrderOptions,
                GetOpenSpotOrdersOptions,
                GetClosedSpotOrdersOptions,
                GetSpotOrderTradesOptions,
                GetSpotUserTradeHistoryOptions,
                CancelSpotOrderOptions,
                GetLeverageOptions,
                SetLeverageOptions,
                GetFuturesSymbolsOptions,
                PlaceFuturesOrderOptions,
                GetFuturesOrderOptions,
                GetOpenFuturesOrdersOptions,
                GetClosedFuturesOrdersOptions,
                CancelFuturesOrderOptions,
                GetFuturesOrderTradesOptions,
                GetFuturesUserTradeHistoryOptions,
                GetPositionsOptions,
                GetMarkPriceKlinesOptions,
                GetIndexPriceKlinesOptions,
                GetLeverageTiersOptions,
                GetDepositAddressesOptions,
                GetFeeOptions,
                GetFundingInfoOptions,
                GetFundingRateHistoryOptions,
                GetMarkPriceOptions,
                GetAllMarkPricesOptions,
                CancelFuturesOrderByClientOrderIdOptions,
                GetFuturesOrderByClientOrderIdOptions,
                EditFuturesOrderOptions,
                EditFuturesOrderByClientOrderIdOptions,
                GetSpotOrderByClientOrderIdOptions,
                EditSpotOrderOptions,
                EditSpotOrderByClientOrderIdOptions,
                CancelSpotOrderByClientOrderIdOptions,
                PlaceFuturesTriggerOrderOptions,
                CancelFuturesTriggerOrderOptions,
                PlaceSpotTriggerOrderOptions,
                CancelSpotTriggerOrderOptions,
                WithdrawOptions,
                GetPositionHistoryOptions,
                SetFuturesTpSlOptions,
                CancelFuturesTpSlOptions,
                TransferOptions
                );
        }
    }
}
