using Microsoft.Data.Sqlite;

namespace storesoftware
{
    public static class DatabaseInit
    {
        public static void Initialize()
        {
            using var con = new SqliteConnection("Data Source=store.db");
            con.Open();

            var cmd = con.CreateCommand();

            cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Roles(
                RoleId INTEGER PRIMARY KEY AUTOINCREMENT,
                RoleName TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Users(
                UserId INTEGER PRIMARY KEY AUTOINCREMENT,
                UserName TEXT NOT NULL UNIQUE,
                Password TEXT NOT NULL,
                RoleId INTEGER NOT NULL,
                FOREIGN KEY(RoleId) REFERENCES Roles(RoleId)
            );

            CREATE TABLE IF NOT EXISTS MenuPermissions(
                PermissionId INTEGER PRIMARY KEY AUTOINCREMENT,
                RoleId INTEGER,
                MenuName TEXT,
                IsAllowed INTEGER
            );
            ";
            cmd.ExecuteNonQuery();

            // ===== SEED MASTER ROLE =====
            cmd.CommandText =
                "INSERT OR IGNORE INTO Roles (RoleId, RoleName) VALUES (1,'Admin')";
            cmd.ExecuteNonQuery();

            // ===== SEED MASTER USER =====
            cmd.CommandText = @"
                INSERT OR IGNORE INTO Users(UserName,Password,RoleId)
                VALUES('mandeep','Cheeto#290',1)";
            cmd.ExecuteNonQuery();
        }
    }
}
