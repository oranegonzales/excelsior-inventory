using System;
using System.Data;
using System.Data.SqlClient;

namespace excelsiorinventory
{
    public class DBHelper
    {
        // sql connection string
        private readonly string connectionString =
            @"Data Source=.\SQLEXPRESS;Initial Catalog=ExcelsiorTechDB;Integrated Security=True";

        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }

        // INVENTORY

        // Adds a new item to inventory
        public void AddInventoryItem(string productName, int quantity, decimal price)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO Inventory (ProductName, Quantity, Price) VALUES (@name, @qty, @price)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", productName);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Retrieves all inventory items
        public DataTable GetInventory()
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT ItemID, ProductName, Quantity, Price FROM Inventory";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Updates an existing inventory item
        public void UpdateInventoryItem(int itemId, string productName, int quantity, decimal price)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Inventory SET ProductName=@name, Quantity=@qty, Price=@price WHERE ItemID=@id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@name", productName);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@id", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Deletes an inventory item
        public void DeleteInventoryItem(int itemId)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Inventory WHERE ItemID=@id";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", itemId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // LOGS

        // Logs an action
        public void LogAction(string username, string action, string productName, string role)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "INSERT INTO logs (Username, Action, ProductName, Role) VALUES (@username, @action, @product, @role)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@action", action);
                    cmd.Parameters.AddWithValue("@product", (object)productName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@role", role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Gets all logs
        public DataTable GetLogs()
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT LogId, Username, Action, ProductName, Role, Timestamp FROM logs ORDER BY Timestamp DESC";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Clears all logs
        public void ClearAllLogs()
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM logs";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // USERS

        // Registers a new user (default role user unless specified)
        public bool RegisterUser(string username, string password, string role = "user")
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string checkSql = "SELECT COUNT(*) FROM Users WHERE Username=@username";
                using (SqlCommand checkCmd = new SqlCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@username", username);
                    int count = (int)checkCmd.ExecuteScalar();
                    if (count > 0) return false;
                }
                string sql = "INSERT INTO Users (Username, Password, Role) VALUES (@username, @password, @role)";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    cmd.Parameters.AddWithValue("@role", role);
                    int rows = cmd.ExecuteNonQuery();
                    return rows > 0;
                }
            }
        }

        // Checks user credentials and returns role if successful, else null
        public string LoginUser(string username, string password)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT Role FROM Users WHERE Username=@username AND Password=@password";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@password", password);
                    object role = cmd.ExecuteScalar();
                    return role?.ToString();
                }
            }
        }

        // Returns all users (for manage users grid)
        public DataTable GetAllUsers()
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "SELECT UserID, Username, Role FROM Users";
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        // Deletes a user by username
        public void DeleteUser(string username)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "DELETE FROM Users WHERE Username=@username";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Updates a user's role
        public void UpdateUserRole(string username, string newRole)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Users SET Role=@role WHERE Username=@username";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@role", newRole);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Updates a user's password
        public void UpdateUserPassword(string username, string newPassword)
        {
            using (SqlConnection conn = GetConnection())
            {
                conn.Open();
                string sql = "UPDATE Users SET Password=@password WHERE Username=@username";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@password", newPassword);
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
