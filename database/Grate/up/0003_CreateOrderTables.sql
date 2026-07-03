CREATE TABLE IF NOT EXISTS Oms.`Order`
(
    OrderId BIGINT NOT NULL AUTO_INCREMENT,
    OrderStatusId SMALLINT NOT NULL,
    ClOrdId CHAR(36) NOT NULL,
    OrderIntentId BIGINT NOT NULL,
    StrategyOrderSideId SMALLINT NOT NULL,
    ExchangeOrderSideId SMALLINT NOT NULL,
    StrategyPrice DECIMAL(16, 4) NOT NULL,
    StrategyId BIGINT NOT NULL,
    CreateDateUtc DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6)),
    UpdateDateUtc DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6)),
    PRIMARY KEY (OrderId),
    UNIQUE KEY UX_Order_ClOrdId (ClOrdId),
    UNIQUE KEY UX_Order_OrderIntentId (OrderIntentId)
);

CREATE TABLE IF NOT EXISTS Oms.OrderFill
(
    OrderId BIGINT NOT NULL,
    TotalQty DECIMAL(16, 4) NOT NULL DEFAULT 0,
    TotalPrice DECIMAL(16, 4) NOT NULL DEFAULT 0,
    CreateDateUtc DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6)),
    PRIMARY KEY (OrderId),
    CONSTRAINT FK_OrderFill_Order
        FOREIGN KEY (OrderId) REFERENCES Oms.`Order` (OrderId)
);

CREATE TABLE IF NOT EXISTS Oms.OrderFillUpdate
(
    OrderId BIGINT NOT NULL,
    ExecutionReportId VARCHAR(128) NOT NULL,
    FillQty DECIMAL(16, 4) NOT NULL,
    FillPricePer DECIMAL(16, 4) NOT NULL,
    FillPriceTotal DECIMAL(16, 4) NOT NULL,
    CreateDateUtc DATETIME(6) NOT NULL DEFAULT (UTC_TIMESTAMP(6)),
    PRIMARY KEY (OrderId, ExecutionReportId),
    CONSTRAINT FK_OrderFillUpdate_Order
        FOREIGN KEY (OrderId) REFERENCES Oms.`Order` (OrderId)
);
