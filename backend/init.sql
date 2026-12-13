-- Gym Management Database Schema
-- PostgreSQL 16+

-- Create tables
CREATE TABLE IF NOT EXISTS "Clients" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "FullName" VARCHAR(200) NOT NULL,
    "Phone" VARCHAR(20) NOT NULL,
    "Email" VARCHAR(100) NOT NULL,
    "RegistrationDate" TIMESTAMP NOT NULL DEFAULT NOW(),
    "Status" VARCHAR(20) NOT NULL DEFAULT 'Active'
);

CREATE TABLE IF NOT EXISTS "Memberships" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "Type" VARCHAR(20) NOT NULL,
    "StartDate" TIMESTAMP NOT NULL,
    "EndDate" TIMESTAMP NOT NULL,
    "TotalVisits" INTEGER NOT NULL DEFAULT 0,
    "UsedVisits" INTEGER NOT NULL DEFAULT 0,
    "Status" VARCHAR(20) NOT NULL DEFAULT 'Active',
    "ClientId" UUID NOT NULL REFERENCES "Clients"("Id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "Visits" (
    "Id" UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    "DateTime" TIMESTAMP NOT NULL DEFAULT NOW(),
    "Trainer" VARCHAR(200),
    "UserId" VARCHAR(100) NOT NULL,
    "MembershipId" UUID NOT NULL REFERENCES "Memberships"("Id") ON DELETE CASCADE
);

-- Indexes for performance
CREATE INDEX IF NOT EXISTS idx_clients_status ON "Clients"("Status");
CREATE INDEX IF NOT EXISTS idx_clients_fullname ON "Clients"("FullName");
CREATE INDEX IF NOT EXISTS idx_memberships_clientid ON "Memberships"("ClientId");
CREATE INDEX IF NOT EXISTS idx_memberships_status ON "Memberships"("Status");
CREATE INDEX IF NOT EXISTS idx_visits_membershipid ON "Visits"("MembershipId");
CREATE INDEX IF NOT EXISTS idx_visits_datetime ON "Visits"("DateTime");

-- Seed data
INSERT INTO "Clients" ("Id", "FullName", "Phone", "Email", "RegistrationDate", "Status") VALUES
    ('a1b2c3d4-e5f6-7890-abcd-ef1234567890', 'Иванов Иван Иванович', '+7 (999) 123-45-67', 'ivanov@mail.com', '2024-01-15', 'Active'),
    ('b2c3d4e5-f6a7-8901-bcde-f12345678901', 'Петрова Мария Сергеевна', '+7 (999) 234-56-78', 'petrova@mail.com', '2024-02-20', 'Active'),
    ('c3d4e5f6-a7b8-9012-cdef-123456789012', 'Сидоров Алексей Петрович', '+7 (999) 345-67-89', 'sidorov@mail.com', '2024-03-10', 'Active'),
    ('d4e5f6a7-b8c9-0123-defa-234567890123', 'Козлова Анна Дмитриевна', '+7 (999) 456-78-90', 'kozlova@mail.com', '2024-04-05', 'Inactive'),
    ('e5f6a7b8-c9d0-1234-efab-345678901234', 'Морозов Дмитрий Владимирович', '+7 (999) 567-89-01', 'morozov@mail.com', '2024-05-12', 'Active');

INSERT INTO "Memberships" ("Id", "Type", "StartDate", "EndDate", "TotalVisits", "UsedVisits", "Status", "ClientId") VALUES
    ('11111111-1111-1111-1111-111111111111', 'Monthly', '2024-11-01', '2024-12-01', 20, 8, 'Active', 'a1b2c3d4-e5f6-7890-abcd-ef1234567890'),
    ('22222222-2222-2222-2222-222222222222', 'Yearly', '2024-06-01', '2025-06-01', 0, 45, 'Active', 'b2c3d4e5-f6a7-8901-bcde-f12345678901'),
    ('33333333-3333-3333-3333-333333333333', 'Quarterly', '2024-09-01', '2024-12-01', 30, 30, 'Completed', 'c3d4e5f6-a7b8-9012-cdef-123456789012'),
    ('44444444-4444-4444-4444-444444444444', 'Single', '2024-10-15', '2024-10-16', 1, 1, 'Completed', 'd4e5f6a7-b8c9-0123-defa-234567890123'),
    ('55555555-5555-5555-5555-555555555555', 'Monthly', '2024-11-15', '2024-12-15', 15, 3, 'Active', 'e5f6a7b8-c9d0-1234-efab-345678901234');

INSERT INTO "Visits" ("Id", "DateTime", "Trainer", "UserId", "MembershipId") VALUES
    ('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '2024-11-20 09:00:00', 'Иванов А.С.', 'system', '11111111-1111-1111-1111-111111111111'),
    ('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '2024-11-21 18:30:00', 'Петрова М.В.', 'system', '11111111-1111-1111-1111-111111111111'),
    ('cccccccc-cccc-cccc-cccc-cccccccccccc', '2024-11-22 10:00:00', NULL, 'system', '22222222-2222-2222-2222-222222222222'),
    ('dddddddd-dddd-dddd-dddd-dddddddddddd', '2024-11-23 17:00:00', 'Сидоров К.Л.', 'system', '22222222-2222-2222-2222-222222222222'),
    ('eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee', '2024-11-24 08:00:00', NULL, 'system', '55555555-5555-5555-5555-555555555555');
