using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using ReportManagementSystem.Properties;

namespace ReportManagementSystem.Helpers
{
    public static class PermissionHelper
    {
        public static List<string> GetUserPermissions(int userId)
        {
            var permissions = new List<string>();

            try
            {
                string connectionString = Settings.Default.DbConnection;

                using (var conn = new SqlConnection(connectionString))
                using (var cmd = new SqlCommand(@"
                                         SELECT 
                        M.Code + '.' + MA.Code AS PermissionKey
                        FROM AccessRight AR
                           INNER JOIN [User] U ON U.UserGroupID = AR.UserGroupID
                           INNER JOIN Module M ON M.ID = AR.ModuleID
                           INNER JOIN ModuleAction MA ON MA.ID = AR.ModuleActionID
                        WHERE U.ID = @UserID
                        AND AR.Active = 1
                        AND M.Active = 1", conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userId);

                    conn.Open();

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            permissions.Add(reader["PermissionKey"].ToString());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching permissions for user {userId}: {ex.Message}");
            }

            return permissions;
        }
    }
}