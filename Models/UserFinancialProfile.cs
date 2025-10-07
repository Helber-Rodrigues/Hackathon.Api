using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hackathon.Api.Models
{
    public class UserFinancialProfile
    {
        public decimal MonthlyIncome { get; set; }
        public decimal TotalExpenses { get; set; }
        public decimal SavingsRate => MonthlyIncome > 0 ? Math.Round((MonthlyIncome - TotalExpenses) / MonthlyIncome, 4) : 0;
        public int Month { get; set; }
        public int Year { get; set; }
    }
}
