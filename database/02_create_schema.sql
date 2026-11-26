CREATE TABLE IF NOT EXISTS brand (
	id INT GENERATED ALWAYS AS IDENTITY,
	name VARCHAR(100) NOT NULL,
	CONSTRAINT pk_brand PRIMARY KEY (id),
	CONSTRAINT ck_brand_name_not_blank CHECK (TRIM(name) <> '')
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_brand_name ON brand (LOWER(TRIM(name)));

CREATE TABLE IF NOT EXISTS vehicle (
	id INT GENERATED ALWAYS AS IDENTITY,
	brand_id INT NOT NULL,
	model VARCHAR(100) NOT NULL,
	year INT NOT NULL,
	license_plate VARCHAR(7) NOT NULL,
	type VARCHAR(20) NOT NULL,
	doors INT,
	engine_capacity INT,
	load_capacity NUMERIC(10, 2),
	CONSTRAINT pk_vehicle PRIMARY KEY (id),
	CONSTRAINT fk_vehicle_brand FOREIGN KEY (brand_id) REFERENCES brand(id) ON DELETE RESTRICT,
	CONSTRAINT ck_vehicle_model_not_blank CHECK (TRIM(model) <> ''),
	CONSTRAINT ck_vehicle_type CHECK (type IN ('car', 'motorcycle', 'truck')),
	CONSTRAINT ck_vehicle_license_plate_format CHECK (license_plate ~ '^[A-Z]{3}[0-9][A-Z0-9][0-9]{2}$'),
	CONSTRAINT ck_vehicle_doors CHECK (
		(type = 'car' AND doors IS NOT NULL and doors > 0)
		OR
		(type <> 'car' AND doors IS NULL)
	),
	CONSTRAINT ck_vehicle_engine_capacity CHECK (
		(type = 'motorcycle' AND engine_capacity IS NOT NULL and engine_capacity > 0)
		OR
		(type <> 'motorcycle' AND engine_capacity IS NULL)
	),
	CONSTRAINT ck_vehicle_load_capacity CHECK (
		(type = 'truck' AND load_capacity IS NOT NULL AND load_capacity > 0)
		OR
		(type <> 'truck' AND load_capacity IS NULL)
	)
);

CREATE UNIQUE INDEX IF NOT EXISTS uq_vehicle_license_plate ON vehicle (UPPER(TRIM(license_plate)));

CREATE OR REPLACE FUNCTION fn_normalize_vehicle_license_plate() RETURNS TRIGGER AS $$
BEGIN
	NEW.license_plate := UPPER(REGEXP_REPLACE(NEW.license_plate, '[^A-Za-z0-9]', '', 'g'));
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_vehicle_normalize_license_plate ON vehicle;
CREATE TRIGGER trg_vehicle_normalize_license_plate
	BEFORE INSERT OR UPDATE on vehicle
	FOR EACH ROW EXECUTE FUNCTION fn_normalize_vehicle_license_plate();


CREATE OR REPLACE FUNCTION fn_validate_vehicle_year() RETURNS TRIGGER AS $$
BEGIN
	IF NEW.year < 1950 OR NEW.year > EXTRACT(YEAR FROM CURRENT_DATE)::INT THEN
		RAISE EXCEPTION 'Year must be between 1950 and %', EXTRACT(YEAR FROM CURRENT_DATE)::INT
		USING ERRCODE = 'check_violation';
	END IF;
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_vehicle_validate_year ON vehicle;
CREATE TRIGGER trg_vehicle_validate_year
	BEFORE INSERT OR UPDATE ON vehicle 
	FOR EACH ROW EXECUTE FUNCTION fn_validate_vehicle_year();

CREATE TABLE IF NOT EXISTS transaction_log (
	id INT GENERATED ALWAYS AS IDENTITY,
	operation_type VARCHAR(10) NOT NULL,
	operation_date TIMESTAMP NOT NULL DEFAULT NOW(),
	vehicle_id INT,
	CONSTRAINT pk_transaction_log PRIMARY KEY (id)
);

CREATE OR REPLACE FUNCTION fn_vehicle_log() RETURNS TRIGGER AS $$
BEGIN
	IF TG_OP = 'DELETE' THEN
		INSERT INTO transaction_log (operation_type, vehicle_id) VALUES (TG_OP, OLD.id);
		RETURN OLD;
	END IF;

	INSERT INTO transaction_log (operation_type, vehicle_id) VALUES (TG_OP, NEW.id);
	RETURN NEW;
END;
$$ LANGUAGE plpgsql;

DROP TRIGGER IF EXISTS trg_vehicle_log ON vehicle;
CREATE TRIGGER trg_vehicle_log 
	AFTER INSERT OR UPDATE OR DELETE ON vehicle 
	FOR EACH ROW EXECUTE FUNCTION fn_vehicle_log();