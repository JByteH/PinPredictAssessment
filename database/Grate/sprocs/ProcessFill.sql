DROP PROCEDURE IF EXISTS Oms.ProcessFill;

CREATE PROCEDURE Oms.ProcessFill(
    IN pClOrdId CHAR(36),
    IN pExecutionReportId VARCHAR(128),
    IN pNewOrderStatusId SMALLINT,
    IN pFillQty DECIMAL(16, 4),
    IN pFillPrice DECIMAL(16, 4)
)
process_fill: BEGIN
    DECLARE vOrderId BIGINT DEFAULT NULL;
    DECLARE vCurrentOrderStatusId SMALLINT DEFAULT NULL;
    DECLARE vExistingFillUpdateCount INT DEFAULT 0;
    DECLARE vFillPriceTotal DECIMAL(16, 4);

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    SET vFillPriceTotal = CAST(pFillQty * pFillPrice AS DECIMAL(16, 4));

    START TRANSACTION;

    SELECT
        OrderId,
        OrderStatusId
    INTO
        vOrderId,
        vCurrentOrderStatusId
    FROM Oms.`Order`
    WHERE ClOrdId = pClOrdId
    FOR UPDATE;

    IF vOrderId IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MYSQL_ERRNO = 51004,
                MESSAGE_TEXT = 'Order was not found for ClOrdId.';
    END IF;

    SELECT COUNT(*)
    INTO vExistingFillUpdateCount
    FROM Oms.OrderFillUpdate
    WHERE OrderId = vOrderId
      AND ExecutionReportId = pExecutionReportId;

    IF vExistingFillUpdateCount > 0 THEN
        COMMIT;

        SELECT
            CAST(0 AS UNSIGNED) AS WasApplied,
            vOrderId AS OrderId;

        LEAVE process_fill;
    END IF;

    IF vCurrentOrderStatusId IN (2, 3, 4, 8, 12) THEN
        SIGNAL SQLSTATE '45000'
            SET MYSQL_ERRNO = 51005,
                MESSAGE_TEXT = 'Cannot apply fill to a terminal order.';
    END IF;

    INSERT INTO Oms.OrderFillUpdate
    (
        OrderId,
        ExecutionReportId,
        FillQty,
        FillPricePer,
        FillPriceTotal
    )
    VALUES
    (
        vOrderId,
        pExecutionReportId,
        pFillQty,
        pFillPrice,
        vFillPriceTotal
    );

    INSERT INTO Oms.OrderFill
    (
        OrderId,
        TotalQty,
        TotalPrice
    )
    VALUES
    (
        vOrderId,
        0,
        0
    )
    ON DUPLICATE KEY UPDATE
        OrderId = OrderId;

    UPDATE Oms.OrderFill
    SET
        TotalQty = TotalQty + pFillQty,
        TotalPrice = TotalPrice + vFillPriceTotal
    WHERE OrderId = vOrderId;

    UPDATE Oms.`Order`
    SET
        OrderStatusId = pNewOrderStatusId,
        UpdateDateUtc = UTC_TIMESTAMP(6)
    WHERE OrderId = vOrderId;

    COMMIT;

    SELECT
        CAST(1 AS UNSIGNED) AS WasApplied,
        vOrderId AS OrderId;
END;
