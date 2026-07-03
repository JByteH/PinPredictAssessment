DROP PROCEDURE IF EXISTS Oms.UpdateOrderStatus;

CREATE PROCEDURE Oms.UpdateOrderStatus(
    IN pClOrdId CHAR(36),
    IN pNewOrderStatusId SMALLINT
)
BEGIN
    DECLARE vOrderId BIGINT DEFAULT NULL;
    DECLARE vCurrentOrderStatusId SMALLINT DEFAULT NULL;

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    IF pClOrdId IS NULL OR pClOrdId = '00000000-0000-0000-0000-000000000000' THEN
        SIGNAL SQLSTATE '45000'
            SET MYSQL_ERRNO = 51100,
                MESSAGE_TEXT = 'ClOrdId is required.';
    END IF;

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
            SET MYSQL_ERRNO = 51101,
                MESSAGE_TEXT = 'Order was not found for ClOrdId.';
    END IF;

    IF pNewOrderStatusId = 0 AND vCurrentOrderStatusId NOT IN (0, 100) THEN
        SIGNAL SQLSTATE '45000'
            SET MYSQL_ERRNO = 51103,
                MESSAGE_TEXT = 'Cannot acknowledge an order unless it is staged or already new.';
    END IF;

    IF vCurrentOrderStatusId IN (2, 3, 4, 8, 12) THEN
        SIGNAL SQLSTATE '45000'
            SET MYSQL_ERRNO = 51102,
                MESSAGE_TEXT = 'Cannot transition a terminal order.';
    END IF;

    UPDATE Oms.`Order`
    SET
        OrderStatusId = pNewOrderStatusId,
        UpdateDateUtc = UTC_TIMESTAMP(6)
    WHERE OrderId = vOrderId;

    COMMIT;

    SELECT vOrderId AS OrderId;
END;
