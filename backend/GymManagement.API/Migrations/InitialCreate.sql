-- EF Core Migration: InitialCreate
-- This script creates the database schema for Gym Management

-- Clients table
CREATE TABLE IF NOT EXISTS "Clients" (
    "Id" UUID NOT NULL PRIMARY KEY,
    "FullName" VARCHAR(200) NOT NULL,
    "Phone" VARCHAR(20) NOT NULL,
    "Email" VARCHAR(100) NOT NULL,
    "RegistrationDate" TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    "Status" VARCHAR(20) NOT NULL
);

-- Memberships table
CREATE TABLE IF NOT EXISTS "Memberships" (
    "Id" UUID NOT NULL PRIMARY KEY,
    "Type" VARCHAR(20) NOT NULL,
    "StartDate" TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    "EndDate" TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    "TotalVisits" INTEGER NOT NULL DEFAULT 0,
    "UsedVisits" INTEGER NOT NULL DEFAULT 0,
    "Status" VARCHAR(20) NOT NULL DEFAULT 'Active',
    "ClientId" UUID NOT NULL,
    CONSTRAINT "FK_Memberships_Clients_ClientId" FOREIGN KEY ("ClientId") 
        REFERENCES "Clients" ("Id") ON DELETE CASCADE
);

-- Visits table
CREATE TABLE IF NOT EXISTS "Visits" (
    "Id" UUID NOT NULL PRIMARY KEY,
    "DateTime" TIMESTAMP WITHOUT TIME ZONE NOT NULL,
    "Trainer" VARCHAR(200) NULL,
    "UserId" VARCHAR(100) NOT NULL,
    "MembershipId" UUID NOT NULL,
    CONSTRAINT "FK_Visits_Memberships_MembershipId" FOREIGN KEY ("MembershipId") 
        REFERENCES "Memberships" ("Id") ON DELETE CASCADE
);

-- Indexes
CREATE INDEX IF NOT EXISTS "IX_Clients_Status" ON "Clients" ("Status");
CREATE INDEX IF NOT EXISTS "IX_Clients_FullName" ON "Clients" ("FullName");
CREATE INDEX IF NOT EXISTS "IX_Memberships_ClientId" ON "Memberships" ("ClientId");
CREATE INDEX IF NOT EXISTS "IX_Memberships_Status" ON "Memberships" ("Status");
CREATE INDEX IF NOT EXISTS "IX_Visits_MembershipId" ON "Visits" ("MembershipId");
CREATE INDEX IF NOT EXISTS "IX_Visits_DateTime" ON "Visits" ("DateTime");
