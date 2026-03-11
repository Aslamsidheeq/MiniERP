

CREATE DATABASE minierp_db
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE minierp_db;

SET NAMES utf8mb4;
SET time_zone = '+00:00';

CREATE TABLE roles (
    Id INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(50) NOT NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UX_roles_name (Name)
) ENGINE=InnoDB;

CREATE TABLE users (
    Id INT NOT NULL AUTO_INCREMENT,
    FullName VARCHAR(150) NOT NULL,
    Email VARCHAR(200) NOT NULL,
    PasswordHash VARCHAR(500) NOT NULL,
    RoleId INT NOT NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    CreatedBy VARCHAR(100) NULL,
    ModifiedAtUtc DATETIME(6) NULL,
    ModifiedBy VARCHAR(100) NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UX_users_email (Email),
    KEY IX_users_roleId (RoleId),
    CONSTRAINT FK_users_roles_roleId
        FOREIGN KEY (RoleId) REFERENCES roles (Id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE products (
    Id INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(150) NOT NULL,
    Sku VARCHAR(80) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    IsActive TINYINT(1) NOT NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    CreatedBy VARCHAR(100) NULL,
    ModifiedAtUtc DATETIME(6) NULL,
    ModifiedBy VARCHAR(100) NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UX_products_sku (Sku)
) ENGINE=InnoDB;

CREATE TABLE customers (
    Id INT NOT NULL AUTO_INCREMENT,
    Name VARCHAR(150) NOT NULL,
    Email VARCHAR(200) NOT NULL,
    PhoneNumber VARCHAR(30) NOT NULL,
    Address VARCHAR(500) NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    CreatedBy VARCHAR(100) NULL,
    ModifiedAtUtc DATETIME(6) NULL,
    ModifiedBy VARCHAR(100) NULL,
    PRIMARY KEY (Id),
    KEY IX_customers_email (Email)
) ENGINE=InnoDB;

CREATE TABLE sales (
    Id INT NOT NULL AUTO_INCREMENT,
    InvoiceNumber VARCHAR(60) NOT NULL,
    CustomerId INT NOT NULL,
    TotalAmount DECIMAL(18,2) NOT NULL,
    SaleDateUtc DATETIME(6) NOT NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    CreatedBy VARCHAR(100) NULL,
    ModifiedAtUtc DATETIME(6) NULL,
    ModifiedBy VARCHAR(100) NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UX_sales_invoiceNumber (InvoiceNumber),
    KEY IX_sales_saleDateUtc (SaleDateUtc),
    KEY IX_sales_customerId (CustomerId),
    CONSTRAINT FK_sales_customers_customerId
        FOREIGN KEY (CustomerId) REFERENCES customers (Id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE sale_items (
    Id INT NOT NULL AUTO_INCREMENT,
    SaleId INT NOT NULL,
    ProductId INT NOT NULL,
    Quantity DECIMAL(18,2) NOT NULL,
    UnitPrice DECIMAL(18,2) NOT NULL,
    LineTotal DECIMAL(18,2) NOT NULL,
    PRIMARY KEY (Id),
    KEY IX_sale_items_saleId (SaleId),
    KEY IX_sale_items_productId (ProductId),
    CONSTRAINT FK_sale_items_sales_saleId
        FOREIGN KEY (SaleId) REFERENCES sales (Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE,
    CONSTRAINT FK_sale_items_products_productId
        FOREIGN KEY (ProductId) REFERENCES products (Id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE stock_ledger (
    Id INT NOT NULL AUTO_INCREMENT,
    ProductId INT NOT NULL,
    QuantityIn DECIMAL(18,2) NOT NULL,
    QuantityOut DECIMAL(18,2) NOT NULL,
    RunningBalance DECIMAL(18,2) NOT NULL,
    MovementDateUtc DATETIME(6) NOT NULL,
    ReferenceType VARCHAR(50) NOT NULL,
    ReferenceNumber VARCHAR(100) NOT NULL,
    PRIMARY KEY (Id),
    KEY IX_stock_ledger_product_movement (ProductId, MovementDateUtc),
    CONSTRAINT FK_stock_ledger_products_productId
        FOREIGN KEY (ProductId) REFERENCES products (Id)
        ON DELETE RESTRICT
        ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE refresh_tokens (
    Id INT NOT NULL AUTO_INCREMENT,
    UserId INT NOT NULL,
    Token VARCHAR(500) NOT NULL,
    ExpiresAtUtc DATETIME(6) NOT NULL,
    IsRevoked TINYINT(1) NOT NULL,
    CreatedAtUtc DATETIME(6) NOT NULL,
    RevokedAtUtc DATETIME(6) NULL,
    PRIMARY KEY (Id),
    UNIQUE KEY UX_refresh_tokens_token (Token),
    KEY IX_refresh_tokens_userId (UserId),
    CONSTRAINT FK_refresh_tokens_users_userId
        FOREIGN KEY (UserId) REFERENCES users (Id)
        ON DELETE CASCADE
        ON UPDATE CASCADE
) ENGINE=InnoDB;

INSERT INTO roles (Name)
VALUES ('Admin'), ('User');

-- Default admin user is seeded by application startup (DbInitializer)
-- Email: admin@minierp.local
-- Password: admin

DROP PROCEDURE IF EXISTS usp_CreateSaleWithItems;

DELIMITER $$

CREATE PROCEDURE usp_CreateSaleWithItems(
    IN p_customer_id INT,
    IN p_items_json JSON
)
BEGIN
    DECLARE v_sale_id INT;
    DECLARE v_invoice_number VARCHAR(60);
    DECLARE v_total_amount DECIMAL(18,2);

    DECLARE EXIT HANDLER FOR SQLEXCEPTION
    BEGIN
        ROLLBACK;
        RESIGNAL;
    END;

    START TRANSACTION;

    IF p_items_json IS NULL OR JSON_LENGTH(p_items_json) = 0 THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'At least one sale item is required.';
    END IF;

    IF NOT EXISTS (SELECT 1 FROM customers WHERE Id = p_customer_id) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Invalid customer.';
    END IF;

    DROP TEMPORARY TABLE IF EXISTS tmp_sale_items;
    CREATE TEMPORARY TABLE tmp_sale_items
    (
        ProductId INT NOT NULL,
        Quantity DECIMAL(18,2) NOT NULL
    );

    INSERT INTO tmp_sale_items(ProductId, Quantity)
    SELECT jt.productId, jt.quantity
    FROM JSON_TABLE(
        p_items_json,
        '$[*]' COLUMNS(
            productId INT PATH '$.productId',
            quantity DECIMAL(18,2) PATH '$.quantity'
        )
    ) jt;

    IF EXISTS (SELECT 1 FROM tmp_sale_items WHERE Quantity <= 0) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Quantity must be greater than zero.';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM tmp_sale_items tsi
        LEFT JOIN products p ON p.Id = tsi.ProductId
        WHERE p.Id IS NULL OR p.IsActive = 0
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'One or more products are invalid or inactive.';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM (
            SELECT ProductId, SUM(Quantity) AS RequiredQty
            FROM tmp_sale_items
            GROUP BY ProductId
        ) req
        LEFT JOIN (
            SELECT ProductId, SUM(QuantityIn - QuantityOut) AS AvailableQty
            FROM stock_ledger
            GROUP BY ProductId
        ) st ON st.ProductId = req.ProductId
        WHERE IFNULL(st.AvailableQty, 0) < req.RequiredQty
    ) THEN
        SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT = 'Insufficient stock for one or more products.';
    END IF;

    SET v_invoice_number = CONCAT('SAL-', DATE_FORMAT(UTC_TIMESTAMP(), '%Y%m%d%H%i%s%f'));

    SELECT ROUND(SUM(tsi.Quantity * p.UnitPrice), 2)
    INTO v_total_amount
    FROM tmp_sale_items tsi
    JOIN products p ON p.Id = tsi.ProductId;

    INSERT INTO sales(InvoiceNumber, CustomerId, TotalAmount, SaleDateUtc, CreatedAtUtc, CreatedBy)
    VALUES(v_invoice_number, p_customer_id, v_total_amount, UTC_TIMESTAMP(), UTC_TIMESTAMP(), 'sp');

    SET v_sale_id = LAST_INSERT_ID();

    INSERT INTO sale_items(SaleId, ProductId, Quantity, UnitPrice, LineTotal)
    SELECT
        v_sale_id,
        tsi.ProductId,
        tsi.Quantity,
        p.UnitPrice,
        ROUND(tsi.Quantity * p.UnitPrice, 2)
    FROM tmp_sale_items tsi
    JOIN products p ON p.Id = tsi.ProductId;

    INSERT INTO stock_ledger(ProductId, QuantityIn, QuantityOut, RunningBalance, MovementDateUtc, ReferenceType, ReferenceNumber)
    SELECT
        req.ProductId,
        0,
        req.RequiredQty,
        IFNULL(st.AvailableQty, 0) - req.RequiredQty,
        UTC_TIMESTAMP(),
        'Sale',
        v_invoice_number
    FROM (
        SELECT ProductId, SUM(Quantity) AS RequiredQty
        FROM tmp_sale_items
        GROUP BY ProductId
    ) req
    LEFT JOIN (
        SELECT ProductId, SUM(QuantityIn - QuantityOut) AS AvailableQty
        FROM stock_ledger
        GROUP BY ProductId
    ) st ON st.ProductId = req.ProductId;

    COMMIT;

    SELECT v_sale_id AS SaleId, v_invoice_number AS InvoiceNumber, v_total_amount AS TotalAmount;

    DROP TEMPORARY TABLE IF EXISTS tmp_sale_items;
END$$

DELIMITER ;
