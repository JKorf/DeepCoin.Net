# DeepCoin.Net examples

Install DeepCoin.Net with `dotnet add package DeepCoin.Net`. The installed package version must provide the API used by these examples.

- [Spot quickstart](01-spot-quickstart.cs) reads market data and balances, then places, looks up, and cancels a limit order.
- [Futures](02-futures.cs) sets leverage, submits an opening order, and closes a position by ID.
- [WebSockets](03-websocket.cs) handles ticker, trade, and candle batches, incremental order book updates, and private user updates.
- [Shared API V2](04-multi-exchange.cs) uses exchange-independent symbol, ticker, and incremental order book capabilities through `ExchangeApi.SharedApi`.
- [Error handling](05-error-handling.cs) retries transient reads and looks up an uncertain order submission by client order ID.

The documentation test compiles these files as independent console programs without executing exchange operations. Running them can contact DeepCoin and execute illustrated orders, position changes, and leverage settings. Review credentials and operations first.

See the [public client interfaces](../../DeepCoin.Net/Interfaces/Clients/ExchangeApi/) for API signatures and the [repository instructions](../../AGENTS.md) for build and test commands.
