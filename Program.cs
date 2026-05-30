using FakeJobPostDetector.Models;
using FakeJobPostDetector.Services;
using FakeJobPostDetector.Utilities;


namespace FakeJobPostDetector
{
    class Program
    {
        static void Main(string[] args)
        {
            JobPost job = new JobPost();

            Console.WriteLine("===== Fake Job Post Detector =====");

            Console.Write("Company Name: ");
            job.CompanyName = Console.ReadLine();

            Console.Write("HR Email: ");
            job.Email = Console.ReadLine();

            Console.Write("Salary Offered: ");
            job.Salary = Convert.ToDouble(Console.ReadLine());

            Console.Write("Has Official Website? (true/false): ");
            job.HasWebsite = Convert.ToBoolean(Console.ReadLine());

            RiskAnalyzer analyzer = new RiskAnalyzer();

            int riskScore = analyzer.CalculateRisk(job);
            string riskLevel = analyzer.GetRiskLevel(riskScore);

            ReportGenerator report = new ReportGenerator();
            report.PrintReport(riskScore, riskLevel);

            DatabaseService db = new DatabaseService();
            db.SaveJob(job, riskScore, riskLevel);
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}