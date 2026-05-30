using MySql.Data.MySqlClient;
using FakeJobPostDetector.Models;

namespace FakeJobPostDetector.Services
{
    public class DatabaseService
    {
        string connectionString =
            "server=localhost;database=FakeJobDB;user=root;password=Dhivya";

        public void SaveJob(JobPost job, int riskScore, string riskLevel)
        {
            using MySqlConnection con = new MySqlConnection(connectionString);

            string query = @"INSERT INTO JobPosts
            (CompanyName, Email, Salary, HasWebsite, RiskScore, RiskLevel)
            VALUES
            (@CompanyName, @Email, @Salary, @HasWebsite, @RiskScore, @RiskLevel)";

            MySqlCommand cmd = new MySqlCommand(query, con);

            cmd.Parameters.AddWithValue("@CompanyName", job.CompanyName);
            cmd.Parameters.AddWithValue("@Email", job.Email);
            cmd.Parameters.AddWithValue("@Salary", job.Salary);
            cmd.Parameters.AddWithValue("@HasWebsite", job.HasWebsite);
            cmd.Parameters.AddWithValue("@RiskScore", riskScore);
            cmd.Parameters.AddWithValue("@RiskLevel", riskLevel);

            con.Open();
            cmd.ExecuteNonQuery();

            Console.WriteLine("Data Saved Successfully!");
        }
    }
}