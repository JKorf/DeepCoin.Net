using System.Threading.Tasks;
using System.Threading;
using DeepCoin.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using DeepCoin.Net.Enums;
using System;
using System.Collections.Generic;

namespace DeepCoin.Net.Interfaces.Clients.ExchangeApi
{
    /// <summary>
    /// DeepCoin Exchange account endpoints. Account endpoints include balance info, withdraw/deposit info and requesting and account settings
    /// </summary>
    public interface IDeepCoinRestClientExchangeApiAccount
    {
        /// <summary>
        /// Get account balances
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/getAccountBalance" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/account/balances
        /// </para>
        /// </summary>
        /// <param name="accountType">["<c>instType</c>"] Account type</param>
        /// <param name="asset">["<c>ccy</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinBalance[]>> GetBalancesAsync(SymbolType accountType, string? asset = null, CancellationToken ct = default);

        /// <summary>
        /// 
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/getAccountBills" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/account/bills
        /// </para>
        /// </summary>
        /// <param name="accountType">["<c>instType</c>"] Account type</param>
        /// <param name="asset">["<c>ccy</c>"] The asset, for example `ETH`</param>
        /// <param name="billType">["<c>type</c>"] Filter by bill type</param>
        /// <param name="startTime">["<c>after</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>before</c>"] Filter by end time</param>
        /// <param name="limit">["<c>limit</c>"] Max number of results, max 100</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinBill[]>> GetBillsAsync(SymbolType accountType, string? asset = null, BillType? billType = null, DateTime? startTime = null, DateTime? endTime = null, int? limit = null, CancellationToken ct = default);

        /// <summary>
        /// Set leverage for a symbol
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/accountSetLeverage" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/account/set-leverage
        /// </para>
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="leverage">["<c>lever</c>"] Leverage</param>
        /// <param name="tradeMode">["<c>mgnMode</c>"] Margin mode</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] Position type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinLeverage>> SetLeverageAsync(string symbol, decimal leverage, TradeMode tradeMode, PositionType positionType, CancellationToken ct = default);

        /// <summary>
        /// Get leverage for a symbol
        /// </summary>
        /// <param name="symbol">["<c>instId</c>"] The symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="tradeMode">["<c>mgnMode</c>"] Margin mode</param>
        /// <param name="positionType">["<c>mrgPosition</c>"] Position type</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinLeverage>> GetLeverageAsync(string symbol, TradeMode tradeMode, PositionType positionType, CancellationToken ct = default);

        /// <summary>
        /// Get list of transferable assets
        /// <para><a href="https://www.deepcoin.com/docs/InternalTransfer/getSupportCoin" /></para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinTransferableAsset[]>> GetTransferableAssetsAsync(CancellationToken ct = default);

        /// <summary>
        /// Transfer an asset to another account
        /// <para><a href="https://www.deepcoin.com/docs/InternalTransfer/goInternalTransfer" /></para>
        /// </summary>
        /// <param name="asset">The asset, for example `ETH`</param>
        /// <param name="quantity">Quantity</param>
        /// <param name="toAccount">To account</param>
        /// <param name="toAccountType">Account type</param>
        /// <param name="clientOrderId">Client order id</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinTransferResult>> TransferAsync(string asset, decimal quantity, string toAccount, AccountType toAccountType, string? clientOrderId = null, CancellationToken ct = default);

        /// <summary>
        /// Get transfer history
        /// <para><a href="https://www.deepcoin.com/docs/InternalTransfer/internalTransferHistory" /></para>
        /// </summary>
        /// <param name="toAccount">Filter by to account</param>
        /// <param name="asset">Filter by asset</param>
        /// <param name="status">Filter by status</param>
        /// <param name="receiverId">Receiver account id</param>
        /// <param name="orderId">Filter by order id</param>
        /// <param name="startTime">Filter by start time</param>
        /// <param name="endTime">Filter by end time</param>
        /// <param name="page">Page number</param>
        /// <param name="pageSize">Max number of results</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinTransferPage>> GetTransferHistoryAsync(string? toAccount = null, string? asset = null, TransferStatus? status = null, string? receiverId = null, string? orderId = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Get deposit history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/assets/deposit" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/asset/deposit-list
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="transactionHash">["<c>txHash</c>"] Filter by transaction hash</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page</param>
        /// <param name="pageSize">["<c>size</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinDepositPage>> GetDepositHistoryAsync(string? asset = null, string? transactionHash = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Get withdrawal history
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/assets/withdraw" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/asset/withdraw-list
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>coin</c>"] Filter by asset, for example `ETH`</param>
        /// <param name="transactionHash">["<c>txHash</c>"] Filter by transaction hash</param>
        /// <param name="startTime">["<c>startTime</c>"] Filter by start time</param>
        /// <param name="endTime">["<c>endTime</c>"] Filter by end time</param>
        /// <param name="page">["<c>page</c>"] Page</param>
        /// <param name="pageSize">["<c>size</c>"] Page size</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinWithdrawPage>> GetWithdrawHistoryAsync(string? asset = null, string? transactionHash = null, DateTime? startTime = null, DateTime? endTime = null, int? page = null, int? pageSize = null, CancellationToken ct = default);

        /// <summary>
        /// Start the user stream and return the listen key which can be used to subscribe to updates in the socket client
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/privateWS/subscribe#get-listenkey" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/listenkey/acquire
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinListenKey>> StartUserStreamAsync(CancellationToken ct = default);

        /// <summary>
        /// Extend the lifetime of a listen key
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/privateWS/subscribe#extend-expiration-time" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/listenkey/extend
        /// </para>
        /// </summary>
        /// <param name="listenKey">["<c>listenkey</c>"] Listen key to extend</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinListenKey>> KeepAliveUserStreamAsync(string listenKey, CancellationToken ct = default);

        /// <summary>
        /// Get trading fees
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/getTradeFee" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/account/trade-fee<br />
        /// </para>
        /// </summary>
        /// <param name="symbolType">["<c>instType</c>"] Symbol type</param>
        /// <param name="symbol">["<c>instId</c>"] Filter by symbol, for example `ETH-USDT-SWAP`</param>
        /// <param name="symbolFamily">["<c>instFamily</c>"] Filter by symbol family. Only applicable to SWAP, e.g. BTC-USDT</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinFeeRate[]>> GetTradeFeeAsync(
            SymbolType symbolType,
            string? symbol = null,
            string? symbolFamily = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get balances on all account types
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/getAllAccountBalances" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/account/all-balances<br />
        /// </para>
        /// </summary>
        /// <param name="accountTypes">["<c>accountType</c>"] Account type filter</param>
        /// <param name="assets">["<c>ccy</c>"] Assets filter</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinAllBalances>> GetAllBalancesAsync(
            IEnumerable<BalanceType>? accountTypes = null,
            IEnumerable<string>? assets = null,
            CancellationToken ct = default);

        /// <summary>
        /// Gets the UID bound to the authenticated API key.
        /// <para>
        /// <a href="https://www.deepcoin.com/docs/DeepCoinAccount/getUID">Current UID API reference</a><br />
        /// Endpoint:<br />
        /// GET /deepcoin/v2/account/uid
        /// </para>
        /// </summary>
        /// <param name="ct">Cancellation token.</param>
        Task<HttpResult<DeepCoinUserId>> GetUserIdAsync(CancellationToken ct = default);

        /// <summary>
        /// Transfers asset units between physical wallets belonging to the API key owner.
        /// <para>
        /// <a href="https://www.deepcoin.com/docs/assets/transfer">Current asset transfer API reference</a><br />
        /// Endpoint:<br />
        /// POST /deepcoin/v2/asset/unified-transfer
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>ccy</c>"] Native currency code.</param>
        /// <param name="quantity">["<c>amt</c>"] Positive amount in asset units.</param>
        /// <param name="userId">["<c>uid</c>"] UID bound to the authenticated API key, in the internal object.</param>
        /// <param name="fromAccount">["<c>fromAcctType</c>"] Source physical wallet, in the internal object.</param>
        /// <param name="toAccount">["<c>toAcctType</c>"] Destination physical wallet, in the internal object.</param>
        /// <param name="clientId">["<c>clientId</c>"] Optional client idempotency identifier.</param>
        /// <param name="ct">Cancellation token.</param>
        Task<HttpResult<DeepCoinV2TransferResult>> TransferAsync(string asset, decimal quantity, long userId, TransferAccountType fromAccount, TransferAccountType toAccount, string? clientId = null, CancellationToken ct = default);

        /// <summary>
        /// Get deposit addresses 
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/assets/chainlist" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/asset/recharge-chain-list<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>currency_id</c>"] Asset name</param>
        /// <param name="languageCode">["<c>lang</c>"] Language code</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinDepositAddresses>> GetDepositAddressesAsync(
            string asset,
            string? languageCode = null,
            CancellationToken ct = default);

        /// <summary>
        /// Get withdraw configuration for an asset
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/assets/withdrawConfig" /><br />
        /// Endpoint:<br />
        /// GET /deepcoin/asset/withdraw-config<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>ccy</c>"] The asset, for example `ETH`</param>
        /// <param name="includeAddresses">["<c>includeAddresses</c>"] Whether to include whitelisted addresses</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinWithdrawConfig[]>> GetWithdrawConfigAsync(
            string asset,
            bool? includeAddresses = null,
            CancellationToken ct = default);

        /// <summary>
        /// Withdraw an asset to a whitelisted address
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/assets/withdrawal" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/asset/withdrawal<br />
        /// </para>
        /// </summary>
        /// <param name="asset">["<c>ccy</c>"] The asset, for example `ETH`</param>
        /// <param name="network">["<c>chain</c>"] Network to use</param>
        /// <param name="quantity">["<c>amt</c>"] Quantity</param>
        /// <param name="addressId">["<c>addressId</c>"] The id of the whitelisted address to withdraw to</param>
        /// <param name="verificationAddress">["<c>toAddr</c>"] Verify the address id matches this address</param>
        /// <param name="memo">["<c>memo</c>"] Memo when required</param>
        /// <param name="accountTypes">["<c>accountTypes</c>"] Account types to withdraw from</param>
        /// <param name="clientId">["<c>clientId</c>"] Client provided id</param>
        /// <param name="remark">["<c>remark</c>"] Remark</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinWithdrawResult>> WithdrawAsync(
            string asset,
            string network,
            decimal quantity,
            string addressId,
            string? verificationAddress = null,
            string? memo = null,
            AccountBalanceType[]? accountTypes = null,
            string? clientId = null,
            string? remark = null,
            CancellationToken ct = default);

        /// <summary>
        /// Cancel a pending withdrawal
        /// <para>
        /// Docs:<br />
        /// <a href="https://www.deepcoin.com/docs/assets/cancelWithdrawal" /><br />
        /// Endpoint:<br />
        /// POST /deepcoin/asset/cancel-withdrawal<br />
        /// </para>
        /// </summary>
        /// <param name="withdrawalId">["<c>wdId</c>"] Id of the withdrawal to cancel</param>
        /// <param name="ct">Cancellation token</param>
        Task<HttpResult<DeepCoinWithdrawCancel>> CancelWithdrawalAsync(string withdrawalId, CancellationToken ct = default);

    }
}
