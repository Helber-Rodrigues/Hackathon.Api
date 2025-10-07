using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hackathon.Api.Models;

namespace Hackathon.Api.Data
{
    public static class MockData
    {
        public static List<Transaction> Transactions => new()
        {
            new Transaction { Id = 1, Description = "Supermercado Pão Doce", Amount = 250.75m, Date = DateTime.Now.AddDays(-3), Type = "debit" },
            new Transaction { Id = 2, Description = "Abastecimento Posto Central", Amount = 120.00m, Date = DateTime.Now.AddDays(-8), Type = "debit" },
            new Transaction { Id = 3, Description = "Netflix Plano", Amount = 39.90m, Date = DateTime.Now.AddDays(-15), Type = "debit" },
            new Transaction { Id = 4, Description = "Salário Empresa X", Amount = 3500.00m, Date = DateTime.Now.AddDays(-25), Type = "credit" },
            new Transaction { Id = 5, Description = "Pagamento Luz", Amount = 180.40m, Date = DateTime.Now.AddDays(-12), Type = "debit" },
            new Transaction { Id = 6, Description = "Recebimento Freelance", Amount = 600.00m, Date = DateTime.Now.AddDays(-20), Type = "credit" }
        };
    }
}
