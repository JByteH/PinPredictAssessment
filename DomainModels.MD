OrderStatus
- All Order Statuses from standard FIX definition.
- OrderStatus New (0) represents the exchange acknowledgment execution report
- Custom OrderStatus 100 to be used as a Staged status


DollarValue
- Object representing price in DollarValue
- Provides Method to convert to cents value

CentsValue
- Object representing price in CentsValue
- Provide method to convert to DollarValue

StrategyOrderSide
- Unknown = 0
- Buy = 1
- Sell = 2

ExchangeOrderSide (Default to StrategyOrderSide for project, but this could be useful depending on who is responsible for modeling markets/pricing)
- Unknown = 0
- Buy = 1
- Sell = 2

Order
- long OrderId (Autoincrment Primary Key)
- OrderStatusId (OrderStatus enum)
- ClOrdId (Randomly generated guid, indexed)
- (short) OrderSide (ExchangeOrderSide enum)
- Symbol (VARCHAR 200)
- Price (Decimal 16,4)
- Qty (Decimal 16,4)
- long OrderIntentId (Unique Index)
- (short) StrategyOrderSide (StrategyOrderSide enum)
- long StrategyId
- CreateDateUTC
- UpdateDateUTC


