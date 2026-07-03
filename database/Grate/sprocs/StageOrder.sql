DROP PROCEDURE IF EXISTS Oms.StageOrder;

CREATE PROCEDURE Oms.StageOrder(
    IN pClOrdId CHAR(36),
    IN pOrderIntentId BIGINT,
    IN pStrategyOrderSideId SMALLINT,
    IN pExchangeOrderSideId SMALLINT,
    IN pStrategyPrice DECIMAL(16, 4),
    IN pStrategyId BIGINT,
    IN pOrderStatusId SMALLINT
)
BEGIN
    INSERT INTO Oms.`Order`
    (
        OrderStatusId,
        ClOrdId,
        OrderIntentId,
        StrategyOrderSideId,
        ExchangeOrderSideId,
        StrategyPrice,
        StrategyId
    )
    VALUES
    (
        pOrderStatusId,
        pClOrdId,
        pOrderIntentId,
        pStrategyOrderSideId,
        pExchangeOrderSideId,
        pStrategyPrice,
        pStrategyId
    );

    SELECT LAST_INSERT_ID() AS OrderId;
END;
