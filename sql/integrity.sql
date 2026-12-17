
-- 1. Проверка складских остатков
CREATE OR REPLACE FUNCTION check_stock_quantity()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW."Quantity" < 0 THEN
        RAISE EXCEPTION
            'Складской остаток не может быть отрицательным';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_check_stock_quantity ON "Stocks";

CREATE TRIGGER trg_check_stock_quantity
BEFORE INSERT OR UPDATE ON "Stocks"
FOR EACH ROW
EXECUTE FUNCTION check_stock_quantity();


-- 2. Проверка движений товаров
CREATE OR REPLACE FUNCTION check_movement_data()
RETURNS TRIGGER AS $$
BEGIN
    IF NEW."Quantity" <= 0 THEN
        RAISE EXCEPTION
            'Количество движения должно быть больше нуля';
    END IF;

    IF NEW."Type" NOT IN ('Поступление', 'Списание') THEN
        RAISE EXCEPTION
            'Недопустимый тип движения товара';
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_check_movement_data ON "Movements";

CREATE TRIGGER trg_check_movement_data
BEFORE INSERT OR UPDATE ON "Movements"
FOR EACH ROW
EXECUTE FUNCTION check_movement_data();
