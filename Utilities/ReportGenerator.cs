namespace FakeJobPostDetector.Utilities
{
    public class ReportGenerator
    {
        public void PrintReport(int riskScore, string riskLevel)
        {
            Console.WriteLine("\n========== REPORT ==========");
            Console.WriteLine($"Risk Score : {riskScore}");
            Console.WriteLine($"Result     : {riskLevel}");
            Console.WriteLine("============================");
        }
    }
}