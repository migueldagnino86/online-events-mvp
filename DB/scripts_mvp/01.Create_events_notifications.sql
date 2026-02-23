CREATE TABLE IF NOT EXISTS events (
  id              BIGSERIAL PRIMARY KEY,
  title           VARCHAR(200) NOT NULL,
  description     TEXT NULL,
  starts_at_utc   TIMESTAMPTZ NOT NULL,
  ends_at_utc     TIMESTAMPTZ NOT NULL,
  venue_name      VARCHAR(200) NULL,
  city            VARCHAR(100) NULL,
  country         VARCHAR(100) NULL,
  created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS event_zones (
  id              BIGSERIAL PRIMARY KEY,
  event_id        BIGINT NOT NULL REFERENCES events(id) ON DELETE CASCADE,
  name            VARCHAR(120) NOT NULL,
  capacity        INT NOT NULL CHECK (capacity >= 0),
  price_amount    NUMERIC(12,2) NOT NULL CHECK (price_amount >= 0),
  price_currency  VARCHAR(3) NOT NULL,
  created_at_utc  TIMESTAMPTZ NOT NULL DEFAULT now(),
  UNIQUE(event_id, name)
);

CREATE INDEX IF NOT EXISTS ix_event_zones_event_id ON event_zones(event_id);

CREATE TABLE IF NOT EXISTS processed_messages (
  message_id      VARCHAR(100) PRIMARY KEY,
  processed_at_utc TIMESTAMPTZ NOT NULL DEFAULT now()
);