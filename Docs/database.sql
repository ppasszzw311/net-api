-- NET-API local database reference
-- Updated: 2026-05-20
--
-- This file is a human-maintained reference for the tables and sample data
-- currently used by the project. Runtime schema creation should still use
-- EF Core migrations:
--
--   dotnet ef database update
--
-- In development, the app also applies migrations automatically on startup
-- when Database:AutoMigrate is true.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS "WeatherForecasts" (
    "Id" INTEGER NOT NULL CONSTRAINT "PK_WeatherForecasts" PRIMARY KEY AUTOINCREMENT,
    "Date" TEXT NOT NULL,
    "TemperatureC" INTEGER NOT NULL,
    "Summary" TEXT NULL
);

CREATE TABLE IF NOT EXISTS "Users" (
    "UserId" TEXT NOT NULL CONSTRAINT "PK_Users" PRIMARY KEY,
    "UserName" TEXT NOT NULL,
    "Password" TEXT NOT NULL,
    "email" TEXT NOT NULL,
    "CreateDate" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "Roles" (
    "RoleId" TEXT NOT NULL CONSTRAINT "PK_Roles" PRIMARY KEY,
    "RoleName" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "UserHasRoles" (
    "RoleId" TEXT NOT NULL CONSTRAINT "PK_UserHasRoles" PRIMARY KEY,
    "UserId" TEXT NOT NULL,
    "CreateDate" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "stock_data" (
    "id" INTEGER NOT NULL CONSTRAINT "PK_stock_data" PRIMARY KEY AUTOINCREMENT,
    "price" TEXT NOT NULL,
    "timestamp" TEXT NOT NULL,
    "symbol" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "nug_users" (
    "uuid" TEXT NOT NULL CONSTRAINT "PK_nug_users" PRIMARY KEY,
    "id" TEXT NOT NULL,
    "password" TEXT NOT NULL,
    "name" TEXT NOT NULL,
    "phone" TEXT NOT NULL,
    "address" TEXT NOT NULL,
    "is_active" INTEGER NOT NULL,
    "created_at" TEXT NOT NULL,
    "updated_at" TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS "nug_store" (
    "uuid" TEXT NOT NULL CONSTRAINT "PK_nug_store" PRIMARY KEY,
    "store_id" TEXT NOT NULL,
    "owner_id" TEXT NOT NULL,
    "store_name" TEXT NOT NULL,
    "store_type" TEXT NOT NULL,
    "phone" TEXT NOT NULL,
    "address" TEXT NOT NULL,
    "is_active" INTEGER NOT NULL,
    "created_at" TEXT NOT NULL,
    "updated_at" TEXT NOT NULL,
    CONSTRAINT "FK_nug_store_nug_users_owner_id" FOREIGN KEY ("owner_id") REFERENCES "nug_users" ("id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "nug_products" (
    "id" INTEGER NOT NULL CONSTRAINT "PK_nug_products" PRIMARY KEY AUTOINCREMENT,
    "store_id" TEXT NOT NULL,
    "name" TEXT NOT NULL,
    "category" TEXT NOT NULL,
    "cost" decimal(10,2) NULL,
    "price" decimal(10,2) NULL,
    "unit" TEXT NOT NULL,
    "unit_count" INTEGER NULL,
    "use_yn" TEXT NOT NULL,
    "created_at" TEXT NOT NULL,
    "updated_at" TEXT NOT NULL,
    CONSTRAINT "FK_nug_products_nug_store_store_id" FOREIGN KEY ("store_id") REFERENCES "nug_store" ("store_id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "nug_refresh_tokens" (
    "id" TEXT NOT NULL CONSTRAINT "PK_nug_refresh_tokens" PRIMARY KEY,
    "user_id" TEXT NOT NULL,
    "token_hash" TEXT NOT NULL,
    "created_at" TEXT NOT NULL,
    "expires_at" TEXT NOT NULL,
    "revoked_at" TEXT NULL,
    "created_by_ip" TEXT NULL,
    "revoked_by_ip" TEXT NULL,
    "replaced_by_token_hash" TEXT NULL,
    CONSTRAINT "FK_nug_refresh_tokens_nug_users_user_id" FOREIGN KEY ("user_id") REFERENCES "nug_users" ("id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "taipower_generation" (
    "time" TEXT NOT NULL CONSTRAINT "PK_taipower_generation" PRIMARY KEY,
    "east_generation" REAL NULL,
    "central_generation" REAL NULL,
    "north_generation" REAL NULL,
    "south_generation" REAL NULL,
    "north_consumption" REAL NULL,
    "south_consumption" REAL NULL,
    "central_consumption" REAL NULL,
    "east_consumption" REAL NULL,
    "created_at" TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS "IX_nug_products_store_id" ON "nug_products" ("store_id");
CREATE UNIQUE INDEX IF NOT EXISTS "IX_nug_refresh_tokens_token_hash" ON "nug_refresh_tokens" ("token_hash");
CREATE INDEX IF NOT EXISTS "IX_nug_refresh_tokens_user_id" ON "nug_refresh_tokens" ("user_id");
CREATE INDEX IF NOT EXISTS "IX_nug_store_owner_id" ON "nug_store" ("owner_id");

-- Sample data
INSERT OR IGNORE INTO "Roles" ("RoleId", "RoleName")
VALUES
    ('admin', 'system admin'),
    ('user', 'normal user');

INSERT OR IGNORE INTO "Users" ("UserId", "UserName", "Password", "email", "CreateDate")
VALUES
    ('demo-user', 'Demo User', 'demo-password', 'demo@example.com', '2026-05-20 00:00:00');

INSERT OR IGNORE INTO "UserHasRoles" ("RoleId", "UserId", "CreateDate")
VALUES
    ('admin', 'demo-user', '2026-05-20 00:00:00');

INSERT OR IGNORE INTO "stock_data" ("id", "price", "timestamp", "symbol")
VALUES
    (1, '100.50', '2026-05-20 09:00:00', 'DEMO');

INSERT OR IGNORE INTO "nug_users" ("uuid", "id", "password", "name", "phone", "address", "is_active", "created_at", "updated_at")
VALUES
    ('11111111-1111-1111-1111-111111111111', 'owner-demo', 'demo-password', 'Demo Owner', '0912345678', 'Taipei', 1, '2026-05-20 00:00:00', '2026-05-20 00:00:00');

INSERT OR IGNORE INTO "nug_store" ("uuid", "store_id", "owner_id", "store_name", "store_type", "phone", "address", "is_active", "created_at", "updated_at")
VALUES
    ('22222222-2222-2222-2222-222222222222', 'store-demo', 'owner-demo', 'Demo Store', 'food', '0223456789', 'Taipei', 1, '2026-05-20 00:00:00', '2026-05-20 00:00:00');

INSERT OR IGNORE INTO "nug_products" ("id", "store_id", "name", "category", "cost", "price", "unit", "unit_count", "use_yn", "created_at", "updated_at")
VALUES
    (1, 'store-demo', 'Demo Product', 'sample', 10.00, 15.00, 'pcs', 1, 'Y', '2026-05-20 00:00:00', '2026-05-20 00:00:00');

INSERT OR IGNORE INTO "taipower_generation" (
    "time",
    "east_generation",
    "central_generation",
    "north_generation",
    "south_generation",
    "north_consumption",
    "south_consumption",
    "central_consumption",
    "east_consumption",
    "created_at"
)
VALUES (
    '2026-05-20 00:00:00',
    120.5,
    450.2,
    380.1,
    620.4,
    400.0,
    610.0,
    430.0,
    110.0,
    '2026-05-20 00:00:00'
);
