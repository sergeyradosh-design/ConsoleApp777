using System;
using System.Data.SqlClient;
class DataAccessor
{
    private string connectionString =
        "Server=(localdb)\\MSSQLLocalDB;Database=UsersDB;Trusted_Connection=True;";
    public bool IsEmailUsed(string email)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "SELECT COUNT(*) FROM Users WHERE Email = @email";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);

                int count = (int)cmd.ExecuteScalar();

                return count > 0;
            }
        }
    }
    public void RegisterUser(string email)
    {
        using (SqlConnection conn = new SqlConnection(connectionString))
        {
            conn.Open();

            string query = "INSERT INTO Users (Email) VALUES (@email)";

            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@email", email);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
class Program
{
    static void Main()
    {
        DataAccessor db = new DataAccessor();
        string email;

        while (true)
        {
            Console.Write("Enter email: ");
            email = Console.ReadLine();

            if (db.IsEmailUsed(email))
            {
                Console.WriteLine("❌ Email already used! Try again.\n");
            }
            else
            {
                break;
            }
        }
        db.RegisterUser(email);
        Console.WriteLine("✅ Registration successful!");
    }
}
