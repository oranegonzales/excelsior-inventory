using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace excelsiorinventory
{
    public class DBHelper
    {
        private readonly string connectionString;

        public DBHelper()
        {
            ConnectionStringSettings settings =
                ConfigurationManager.ConnectionStrings["ExcelsiorTechDB"];

            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new ConfigurationErrorsException(
                    "Missing the ExcelsiorTechDB connection string in App.config.");
            }

            connectionString = settings.ConnectionString;
        }

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        public void AddInventoryItem(string productName, int quantity, decimal price)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Inventory (ProductName, Quantity, Price) VALUES (@name, @qty, @price)",
                conn))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = productName;
                cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
                SqlParameter priceParameter = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                priceParameter.Precision = 18;
                priceParameter.Scale = 2;
                priceParameter.Value = price;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetInventory()
        {
            using (SqlConnection conn = GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT ItemID, ProductName, Quantity, Price FROM Inventory ORDER BY ProductName",
                conn))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void UpdateInventoryItem(int itemId, string productName, int quantity, decimal price)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Inventory SET ProductName=@name, Quantity=@qty, Price=@price WHERE ItemID=@id",
                conn))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200).Value = productName;
                cmd.Parameters.Add("@qty", SqlDbType.Int).Value = quantity;
                SqlParameter priceParameter = cmd.Parameters.Add("@price", SqlDbType.Decimal);
                priceParameter.Precision = 18;
                priceParameter.Scale = 2;
                priceParameter.Value = price;
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = itemId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteInventoryItem(int itemId)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM Inventory WHERE ItemID=@id",
                conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = itemId;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void LogAction(string username, string action, string productName, string role)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "INSERT INTO Logs (Username, Action, ProductName, Role) VALUES (@username, @action, @product, @role)",
                conn))
            {
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                cmd.Parameters.Add("@action", SqlDbType.NVarChar, 100).Value = action;
                cmd.Parameters.Add("@product", SqlDbType.NVarChar, 200).Value =
                    (object)productName ?? DBNull.Value;
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 32).Value = role;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetLogs()
        {
            using (SqlConnection conn = GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT LogId, Username, Action, ProductName, Role, Timestamp FROM Logs ORDER BY Timestamp DESC",
                conn))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void ClearAllLogs()
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM Logs", conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool RegisterUser(string username, string password, string role = "user")
        {
            string normalizedRole = NormalizeRole(role);
            string passwordHash = PasswordSecurity.HashPassword(password);

            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                using (SqlTransaction transaction = conn.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (SqlCommand check = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WITH (UPDLOCK, HOLDLOCK) WHERE Username=@username",
                        conn,
                        transaction))
                    {
                        check.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                        if (Convert.ToInt32(check.ExecuteScalar()) > 0)
                        {
                            transaction.Rollback();
                            return false;
                        }
                    }

                    int userCount;
                    using (SqlCommand count = new SqlCommand(
                        "SELECT COUNT(*) FROM Users WITH (UPDLOCK, HOLDLOCK)",
                        conn,
                        transaction))
                    {
                        userCount = Convert.ToInt32(count.ExecuteScalar());
                    }

                    string assignedRole = userCount == 0 ? "superadmin" : normalizedRole;
                    using (SqlCommand insert = new SqlCommand(
                        "INSERT INTO Users (Username, Password, Role) VALUES (@username, @password, @role)",
                        conn,
                        transaction))
                    {
                        insert.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                        insert.Parameters.Add("@password", SqlDbType.NVarChar, 512).Value = passwordHash;
                        insert.Parameters.Add("@role", SqlDbType.NVarChar, 32).Value = assignedRole;
                        insert.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
            }
        }

        public string LoginUser(string username, string password)
        {
            string storedPassword = null;
            string role = null;

            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT Password, Role FROM Users WHERE Username=@username",
                conn))
            {
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader(CommandBehavior.SingleRow))
                {
                    if (reader.Read())
                    {
                        storedPassword = reader.GetString(0);
                        role = reader.GetString(1);
                    }
                }

                if (!PasswordSecurity.VerifyPassword(password, storedPassword))
                {
                    return null;
                }

                if (!PasswordSecurity.IsPasswordHash(storedPassword))
                {
                    using (SqlCommand upgrade = new SqlCommand(
                        "UPDATE Users SET Password=@password WHERE Username=@username",
                        conn))
                    {
                        upgrade.Parameters.Add("@password", SqlDbType.NVarChar, 512).Value =
                            PasswordSecurity.HashPassword(password);
                        upgrade.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                        upgrade.ExecuteNonQuery();
                    }
                }

                return role;
            }
        }

        public DataTable GetAllUsers()
        {
            using (SqlConnection conn = GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(
                "SELECT UserID, Username, Role FROM Users ORDER BY Username",
                conn))
            {
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public void DeleteUser(string username)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "DELETE FROM Users WHERE Username=@username",
                conn))
            {
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUserRole(string username, string newRole)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Role=@role WHERE Username=@username",
                conn))
            {
                cmd.Parameters.Add("@role", SqlDbType.NVarChar, 32).Value = NormalizeRole(newRole);
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateUserPassword(string username, string newPassword)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE Users SET Password=@password WHERE Username=@username",
                conn))
            {
                cmd.Parameters.Add("@password", SqlDbType.NVarChar, 512).Value =
                    PasswordSecurity.HashPassword(newPassword);
                cmd.Parameters.Add("@username", SqlDbType.NVarChar, 100).Value = username;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static string NormalizeRole(string role)
        {
            if (string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                return "admin";
            }

            if (string.Equals(role, "superadmin", StringComparison.OrdinalIgnoreCase))
            {
                return "superadmin";
            }

            return "user";
        }
    }
}
