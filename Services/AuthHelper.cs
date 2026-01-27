using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

namespace leonteva_OknoAvt.Services
{
    public class User
    {
        public int id { get; set; }
        public string login { get; set; }
        public string password_hash { get; set; }
        public string role { get; set; }
    }

    public static class AuthHelper
    {
        private static string ConnectionString =>
            ConfigurationManager.ConnectionStrings["avtosalonConnection"]?.ConnectionString ??
            @"Data Source=DESKTOP-7KNBIT5;Initial Catalog=avtosalon;Integrated Security=True";
        public static bool VerifyPassword(string login, string password)
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                using (var command = new SqlCommand("SELECT password_hash FROM Users WHERE login = @login", connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    connection.Open();

                    var hash = command.ExecuteScalar()?.ToString();
                    return hash != null && hash == HashPassword(password);
                }
            }
            catch { return false; }
        }
        public static User FindUserByLogin(string login)// поиск юзера
        {
            try
            {
                using (var connection = new SqlConnection(ConnectionString))
                using (var command = new SqlCommand("SELECT id, login, password_hash, role FROM Users WHERE login = @login", connection))
                {
                    command.Parameters.AddWithValue("@login", login);
                    connection.Open();

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                id = reader.GetInt32(0),
                                login = reader.GetString(1),
                                password_hash = reader.GetString(2),
                                role = reader.GetString(3)
                            };
                        }
                    }
                }
            }
            catch { }
            return null;
        }
        public static string HashPassword(string password)// хеш
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return BitConverter.ToString(bytes).Replace("-", "").ToLower();
            }
        }
        //public static bool TestConnection()
        //{
        //    try
        //    {
        //        using (var connection = new SqlConnection(ConnectionString))
        //        {
        //            connection.Open();
        //            return true;
        //        }
        //    }
        //    catch { return false; }
        //}
    }
}