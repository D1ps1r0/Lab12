using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using ProductCatalogMVC.Data;
namespace ProductCatalogMVC.Migrations;
[DbContext(typeof(AppDbContext))]
[Migration("20261116000000_InitialCreate")]
public sealed class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE "AspNetRoles" (
                "Id" TEXT NOT NULL PRIMARY KEY, "Name" TEXT NULL, "NormalizedName" TEXT NULL, "ConcurrencyStamp" TEXT NULL
            );
            CREATE TABLE "AspNetUsers" (
                "Id" TEXT NOT NULL PRIMARY KEY, "UserName" TEXT NULL, "NormalizedUserName" TEXT NULL,
                "Email" TEXT NULL, "NormalizedEmail" TEXT NULL, "EmailConfirmed" INTEGER NOT NULL,
                "PasswordHash" TEXT NULL, "SecurityStamp" TEXT NULL, "ConcurrencyStamp" TEXT NULL,
                "PhoneNumber" TEXT NULL, "PhoneNumberConfirmed" INTEGER NOT NULL,
                "TwoFactorEnabled" INTEGER NOT NULL, "LockoutEnd" TEXT NULL,
                "LockoutEnabled" INTEGER NOT NULL, "AccessFailedCount" INTEGER NOT NULL
            );
            CREATE TABLE "Categories" (
                "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, "Name" TEXT NOT NULL
            );
            CREATE TABLE "Products" (
                "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, "Name" TEXT NOT NULL,
                "Description" TEXT NOT NULL, "Price" REAL NOT NULL,
                "CategoryId" INTEGER NOT NULL,
                FOREIGN KEY ("CategoryId") REFERENCES "Categories"("Id") ON DELETE RESTRICT
            );
            CREATE TABLE "AspNetRoleClaims" (
                "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, "RoleId" TEXT NOT NULL,
                "ClaimType" TEXT NULL, "ClaimValue" TEXT NULL,
                FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles"("Id") ON DELETE CASCADE
            );
            CREATE TABLE "AspNetUserClaims" (
                "Id" INTEGER NOT NULL PRIMARY KEY AUTOINCREMENT, "UserId" TEXT NOT NULL,
                "ClaimType" TEXT NULL, "ClaimValue" TEXT NULL,
                FOREIGN KEY ("UserId") REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE
            );
            CREATE TABLE "AspNetUserLogins" (
                "LoginProvider" TEXT NOT NULL, "ProviderKey" TEXT NOT NULL, "ProviderDisplayName" TEXT NULL,
                "UserId" TEXT NOT NULL, PRIMARY KEY ("LoginProvider", "ProviderKey"),
                FOREIGN KEY ("UserId") REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE
            );
            CREATE TABLE "AspNetUserRoles" (
                "UserId" TEXT NOT NULL, "RoleId" TEXT NOT NULL, PRIMARY KEY ("UserId", "RoleId"),
                FOREIGN KEY ("UserId") REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE,
                FOREIGN KEY ("RoleId") REFERENCES "AspNetRoles"("Id") ON DELETE CASCADE
            );
            CREATE TABLE "AspNetUserTokens" (
                "UserId" TEXT NOT NULL, "LoginProvider" TEXT NOT NULL, "Name" TEXT NOT NULL,
                "Value" TEXT NULL, PRIMARY KEY ("UserId", "LoginProvider", "Name"),
                FOREIGN KEY ("UserId") REFERENCES "AspNetUsers"("Id") ON DELETE CASCADE
            );
            CREATE UNIQUE INDEX "RoleNameIndex" ON "AspNetRoles"("NormalizedName");
            CREATE UNIQUE INDEX "UserNameIndex" ON "AspNetUsers"("NormalizedUserName");
            CREATE INDEX "EmailIndex" ON "AspNetUsers"("NormalizedEmail");
            CREATE INDEX "IX_AspNetRoleClaims_RoleId" ON "AspNetRoleClaims"("RoleId");
            CREATE INDEX "IX_AspNetUserClaims_UserId" ON "AspNetUserClaims"("UserId");
            CREATE INDEX "IX_AspNetUserLogins_UserId" ON "AspNetUserLogins"("UserId");
            CREATE INDEX "IX_AspNetUserRoles_RoleId" ON "AspNetUserRoles"("RoleId");
            CREATE UNIQUE INDEX "IX_Categories_Name" ON "Categories"("Name");
            CREATE INDEX "IX_Products_CategoryId" ON "Products"("CategoryId");
            """);
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE IF EXISTS "Products";
            DROP TABLE IF EXISTS "AspNetRoleClaims";
            DROP TABLE IF EXISTS "AspNetUserClaims";
            DROP TABLE IF EXISTS "AspNetUserLogins";
            DROP TABLE IF EXISTS "AspNetUserRoles";
            DROP TABLE IF EXISTS "AspNetUserTokens";
            DROP TABLE IF EXISTS "Categories";
            DROP TABLE IF EXISTS "AspNetRoles";
            DROP TABLE IF EXISTS "AspNetUsers";
            """);
    }
}
