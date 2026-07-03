# OMS Tables
- Create the following tables in the "Oms" database using grate upscripts.

## Order Table
- Main order table storing the OrderDto object
- CreateDateUTC
- UpdateDateUTC

## OrderFill Table
- Table that stores a running fill/fillprice of the Order
- Decimal(16,4) for all columns
- OrderId as PrimaryKey
- TotalQty (Decimal 16,4)
- TotalPrice (Decimal 16,4)
- CreateDateUTC
- UpdateDateUTC

## OrderFillUpdate Table
- Table that idempotently handles order fills
- OrderId column as PrimaryKey for joins
- ExecutionReportId (Idempotent Identifier for Fills)
- FillQty (Decimal 16,4)
- FillPricePer (Decimal 16,4)
- FillPriceTotal (Decimal 16,4)
- CreateDateUTC

# Enum Tables
- For all domain enums or enums that appear in Dtos, create a "database" with num OmsRefs with a table for each enum, the values, and a description. This is useful for debugging and query purposes

# Stored Procedure
- ProcessFill(ClOrdId, ExecutionReportId, NewOrderStatusId, FillQty, FillPrice)
	- Try to insert into OrderFillUpdate. If duplicate key, just safely exit
	- Validate OrderStatus transition. Get current orderstatus. If current Order Status is terminal, (Filled, Cancelled, etc...) return a MySQL error that we will catch in infrastructure
	- If it successfully exists, update the OrderFill table with the new total fill
	- Update the OrderStatus on the OrderTable to reflect the new order status

- UpdateOrderStatus(ClOrdId, NewOrderStatusId)
	- Validate OrderStatus transition. Get current orderstatus. If current Order Status is terminal, (Filled, Cancelled, etc...) return a MySQL error that we will catch in infrastructure
	- When NewOrderStatusId is New (acknowledged), only allow the transition from Staged or New

