using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Testing;
using NUnit.Framework;
using System.Threading.Tasks;
using DeepCoin.Net.Clients;
using DeepCoin.Net.Enums;
using System.Linq;

namespace DeepCoin.Net.UnitTests
{
    [TestFixture]
    public class RestRequestTests
    {
        [Test]
         public async Task ValidateAccountCalls()
        {
            var client = new DeepCoinRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new DeepCoinCredentials("123", "456", "789");
            });
            var tester = new RestRequestValidator<DeepCoinRestClient>(client, "Endpoints/Exchange/Account", "https://api.deepcoin.com", IsAuthenticated, nestedPropertyForCompare: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetBalancesAsync(SymbolType.Spot), "GetBalances", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetBillsAsync(SymbolType.Spot), "GetBills", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.SetLeverageAsync("123", 0.1m, TradeMode.Cross, PositionType.Merge), "SetLeverage", nestedJsonProperty: "data");
            //await tester.ValidateAsync(client => client.ExchangeApi.Account.TransferAsync("123", 0.1m, "123", AccountType.Email), "Transfer", nestedJsonProperty: "data");
            //await tester.ValidateAsync(client => client.ExchangeApi.Account.GetTransferHistoryAsync(), "GetTransferHistory", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetDepositHistoryAsync(), "GetDepositHistory", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetWithdrawHistoryAsync(), "GetWithdrawHistory", nestedJsonProperty: "data", ignoreProperties:
               ["createTime", "txHash", "address", "amount", "coin", "status"]);
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetTradeFeeAsync(SymbolType.Spot), "GetTradeFee", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetAllBalancesAsync(), "GetAllBalances", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetTradeFeeAsync(SymbolType.Swap, "BTC-USDT-SWAP", "BTC-USDT"), "GetTradeFeeV2", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetAllBalancesAsync([BalanceType.Spot, BalanceType.UsdtSwap, BalanceType.CoinSwap], ["USDT", "BTC"]), "GetAllBalancesV2", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetDepositAddressesAsync("123"), "GetDepositAddresses", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.GetWithdrawConfigAsync("123"), "GetWithdrawConfig", nestedJsonProperty: "data.data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.WithdrawAsync("123", "123", 0.1m, "123"), "Withdraw", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Account.CancelWithdrawalAsync("123"), "CancelWithdrawal", nestedJsonProperty: "data");
        }

        [Test]
        public async Task ValidateExchangeDataCalls()
        {
            var client = new DeepCoinRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new DeepCoinCredentials("123", "456", "789");
            });
            var tester = new RestRequestValidator<DeepCoinRestClient>(client, "Endpoints/Exchange/ExchangeData", "https://api.deepcoin.com", IsAuthenticated, nestedPropertyForCompare: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetTickersAsync(Enums.SymbolType.Spot), "GetTickers", ignoreProperties: ["lastSz", "sodUtc0", "sodUtc8"]);
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetSymbolsAsync(SymbolType.Swap), "GetSymbols", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetKlinesAsync("123", KlineInterval.FiveMinutes), "GetKlines", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetOrderBookAsync("123"), "GetOrderBook", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetFundingRateAsync(ProductGroup.USDTMargined), "GetFundingRate", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetMarkPricesAsync(SymbolType.Swap), "GetMarkPrice", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetOpenInterestAndVolumeAsync("ETH-USDT-SWAP"), "GetOpenInterestAndVolume", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetLongShortRatioAsync("ETH-USDT-SWAP"), "GetLongShortRatio", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetTakerBuySellVolumeAsync("ETH-USDT-SWAP"), "GetTakerBuySellVolume", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.ExchangeData.GetFundingRateHistoryAsync("ETHUSDT"), "GetFundingRateHistory", nestedJsonProperty: "data.rows");
        }

        [Test]
        public async Task ValidateTradingCalls()
        {
            var client = new DeepCoinRestClient(opts =>
            {
                opts.AutoTimestamp = false;
                opts.ApiCredentials = new DeepCoinCredentials("123", "456", "789");
            });
            var tester = new RestRequestValidator<DeepCoinRestClient>(client, "Endpoints/Exchange/Trading", "https://api.deepcoin.com", IsAuthenticated, nestedPropertyForCompare: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetPositionsAsync(SymbolType.Swap), "GetPositions", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.PlaceOrderAsync("123", OrderSide.Buy, OrderType.Limit, 0.1m), "PlaceOrder", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.EditOrderAsync("123"), "EditOrder", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.CancelOrderAsync("123", "123"), "CancelOrder", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.CancelOrdersAsync(["123"]), "CancelOrders", nestedJsonProperty: "data.errorList");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.CancelAllOrdersAsync("123", ProductGroup.CoinMargined, TradeMode.Isolated, PositionType.Merge), "CancelAllOrders", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetUserTradesAsync(SymbolType.Swap), "GetUserTrades", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetOrderAsync("BTC-USDT-SWAP", "42", "client42"), "GetOrderInfo", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetOpenOrderAsync("123", "123"), "GetOrder", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetClosedOrderAsync("123", "123"), "GetClosedOrder", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetClosedOrdersAsync(SymbolType.Swap), "GetClosedOrders", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.GetOpenOrdersAsync("123"), "GetOpenOrders", nestedJsonProperty: "data");
            await tester.ValidateAsync(client => client.ExchangeApi.Trading.SetTpSlAsync("123"), "SetTpSl");
        }

        private bool IsAuthenticated(IHttpResult result)
        {
            return result.RequestHeaders.Any(x => x.Key == "DC-ACCESS-SIGN");
        }
    }
}
