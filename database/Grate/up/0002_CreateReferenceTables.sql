CREATE TABLE IF NOT EXISTS OmsRefs.OrderStatus
(
    OrderStatusId SMALLINT NOT NULL,
    FixCode VARCHAR(4) NOT NULL,
    Name VARCHAR(64) NOT NULL,
    Description VARCHAR(256) NOT NULL,
    IsTerminal BOOL NOT NULL,
    IsCustom BOOL NOT NULL,
    PRIMARY KEY (OrderStatusId)
);

INSERT INTO OmsRefs.OrderStatus
(
    OrderStatusId,
    FixCode,
    Name,
    Description,
    IsTerminal,
    IsCustom
)
VALUES
    (0, '0', 'New', 'FIX OrdStatus New', FALSE, FALSE),
    (1, '1', 'PartiallyFilled', 'FIX OrdStatus Partially filled', FALSE, FALSE),
    (2, '2', 'Filled', 'FIX OrdStatus Filled', TRUE, FALSE),
    (3, '3', 'DoneForDay', 'FIX OrdStatus Done for day', TRUE, FALSE),
    (4, '4', 'Canceled', 'FIX OrdStatus Canceled', TRUE, FALSE),
    (5, '5', 'Replaced', 'FIX OrdStatus Replaced', FALSE, FALSE),
    (6, '6', 'PendingCancel', 'FIX OrdStatus Pending cancel', FALSE, FALSE),
    (7, '7', 'Stopped', 'FIX OrdStatus Stopped', FALSE, FALSE),
    (8, '8', 'Rejected', 'FIX OrdStatus Rejected', TRUE, FALSE),
    (9, '9', 'Suspended', 'FIX OrdStatus Suspended', FALSE, FALSE),
    (10, 'A', 'PendingNew', 'FIX OrdStatus Pending new', FALSE, FALSE),
    (11, 'B', 'Calculated', 'FIX OrdStatus Calculated', FALSE, FALSE),
    (12, 'C', 'Expired', 'FIX OrdStatus Expired', TRUE, FALSE),
    (13, 'D', 'AcceptedForBidding', 'FIX OrdStatus Accepted for bidding', FALSE, FALSE),
    (14, 'E', 'PendingReplace', 'FIX OrdStatus Pending replace', FALSE, FALSE),
    (100, '100', 'Staged', 'Internal staged status before exchange submission', FALSE, TRUE)
ON DUPLICATE KEY UPDATE
    FixCode = VALUES(FixCode),
    Name = VALUES(Name),
    Description = VALUES(Description),
    IsTerminal = VALUES(IsTerminal),
    IsCustom = VALUES(IsCustom);

CREATE TABLE IF NOT EXISTS OmsRefs.StrategyOrderSide
(
    StrategyOrderSideId SMALLINT NOT NULL,
    Name VARCHAR(64) NOT NULL,
    Description VARCHAR(256) NOT NULL,
    PRIMARY KEY (StrategyOrderSideId)
);

INSERT INTO OmsRefs.StrategyOrderSide
(
    StrategyOrderSideId,
    Name,
    Description
)
VALUES
    (0, 'Unknown', 'Unknown strategy side'),
    (1, 'Buy', 'Strategy buy side'),
    (2, 'Sell', 'Strategy sell side')
ON DUPLICATE KEY UPDATE
    Name = VALUES(Name),
    Description = VALUES(Description);

CREATE TABLE IF NOT EXISTS OmsRefs.ExchangeOrderSide
(
    ExchangeOrderSideId SMALLINT NOT NULL,
    Name VARCHAR(64) NOT NULL,
    Description VARCHAR(256) NOT NULL,
    PRIMARY KEY (ExchangeOrderSideId)
);

INSERT INTO OmsRefs.ExchangeOrderSide
(
    ExchangeOrderSideId,
    Name,
    Description
)
VALUES
    (0, 'Unknown', 'Unknown exchange side'),
    (1, 'Buy', 'Exchange buy side'),
    (2, 'Sell', 'Exchange sell side')
ON DUPLICATE KEY UPDATE
    Name = VALUES(Name),
    Description = VALUES(Description);
