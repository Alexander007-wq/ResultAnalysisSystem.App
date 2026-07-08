using System;
using System.Collections.Generic;
using System.Text;

namespace ResultAnalysisSystem.Application.Services
{
    public class GradingService
    {
        public string GetGrade(decimal score)
        {
            if (score >= 70 && score <= 100)
            {
                return "A";
            }

            if (score >= 60)
            {
                return "B";
            }

            if (score >= 50)
            {
                return "C";
            }

            if (score >= 45)
            {
                return "D";
            }

            if (score >= 40)
            {
                return "E";
            }

            return "F";
        }

        public decimal GetGradePoint(decimal score)
        {
            if (score >= 70 && score <= 100)
            {
                return 5.00m;
            }

            if (score >= 60)
            {
                return 4.00m;
            }

            if (score >= 50)
            {
                return 3.00m;
            }

            if (score >= 45)
            {
                return 2.00m;
            }

            if (score >= 40)
            {
                return 1.00m;
            }

            return 0.00m;
        }

        public bool IsPassed(decimal score, int? coursePassMark)
        {
            int effectivePassMark = coursePassMark ?? 40;

            return score >= effectivePassMark;
        }

        public string GetRemark(decimal score, int? coursePassMark)
        {
            return IsPassed(score, coursePassMark) ? "Passed" : "Failed";
        }

        public bool IsValidScore(decimal score)
        {
            return score >= 0 && score <= 100;
        }
    }
}
