using FakeJobPostDetector.Models;

namespace FakeJobPostDetector.Services
{
    public class RiskAnalyzer
    {
        public int CalculateRisk(JobPost job)
        {
            int risk = 0;

            if (job.Salary > 2000000)
                risk += 30;

            if (job.Email.Contains("gmail.com"))
                risk += 30;

            if (!job.HasWebsite)
                risk += 40;

            return risk;
        }

        public string GetRiskLevel(int risk)
        {
            if (risk >= 70)
                return "High Risk - Potential Scam";
            else if (risk >= 40)
                return "Medium Risk - Verify Carefully";
            else
                return "Low Risk - Looks Genuine";
        }
    }
}