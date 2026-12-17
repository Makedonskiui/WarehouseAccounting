
CREATE OR REPLACE PROCEDURE register_movement(
    IN p_product_id INTEGER,
    IN p_warehouse_id INTEGER,
    IN p_user_id INTEGER,
    IN p_type TEXT,
    IN p_quantity NUMERIC,
    IN p_comment TEXT DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
DECLARE
    v_stock_id INTEGER;
    v_current_quantity NUMERIC;
BEGIN
    -- Проверка входных данных
    IF p_quantity <= 0 THEN
        RAISE EXCEPTION 'Количество должно быть больше нуля';
    END IF;

    IF p_type NOT IN ('Поступление', 'Списание') THEN
        RAISE EXCEPTION 'Недопустимый тип движения';
    END IF;

    IF p_type = 'Поступление' THEN

        -- Создаём остаток или увеличиваем существующий
        INSERT INTO "Stocks" ("ProductId", "WarehouseId", "Quantity")
        VALUES (p_product_id, p_warehouse_id, p_quantity)
        ON CONFLICT ("ProductId", "WarehouseId")
        DO UPDATE
        SET "Quantity" =
            "Stocks"."Quantity" + EXCLUDED."Quantity";

    ELSE

        -- Находим остаток и блокируем строку
        SELECT "Id", "Quantity"
        INTO v_stock_id, v_current_quantity
        FROM "Stocks"
        WHERE "ProductId" = p_product_id
          AND "WarehouseId" = p_warehouse_id
        FOR UPDATE;

        IF NOT FOUND OR v_current_quantity < p_quantity THEN
            RAISE EXCEPTION 'Недостаточно товара на складе';
        END IF;

        -- Уменьшаем остаток
        UPDATE "Stocks"
        SET "Quantity" = "Quantity" - p_quantity
        WHERE "Id" = v_stock_id;

    END IF;

    -- Записываем движение товара
    INSERT INTO "Movements"
    (
        "ProductId",
        "WarehouseId",
        "UserId",
        "Type",
        "Quantity",
        "Date",
        "Comment"
    )
    VALUES
    (
        p_product_id,
        p_warehouse_id,
        p_user_id,
        p_type,
        p_quantity,
        NOW(),
        p_comment
    );
END;
$$;
