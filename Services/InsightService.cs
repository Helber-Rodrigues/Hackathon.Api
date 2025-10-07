using Hackathon.Api.Data;
using Hackathon.Api.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hackathon.Api.Services
{
    public class InsightService
    {
        // Simula categorização simples por heurística (mock da IA)
        public List<Transaction> CategorizeTransactions()
        {
            var transactions = MockData.Transactions.Select(t => new Transaction
            {
                Id = t.Id,
                Description = t.Description,
                Amount = t.Amount,
                Date = t.Date,
                Type = t.Type,
                Account = t.Account
            }).ToList();


            foreach (var t in transactions)
            {
                var desc = t.Description?.ToLowerInvariant() ?? string.Empty;
                if (desc.Contains("supermerc") || desc.Contains("mercado") || desc.Contains("padaria"))
                    t.Category = "Alimentação";
                else if (desc.Contains("posto") || desc.Contains("gasolina") || desc.Contains("abaste"))
                    t.Category = "Transporte";
                else if (desc.Contains("salário") || desc.Contains("salario") || desc.Contains("recebimento") || desc.Contains("freelance"))
                    t.Category = "Renda";
                else if (desc.Contains("luz") || desc.Contains("agua") || desc.Contains("internet") || desc.Contains("telefone"))
                    t.Category = "Contas";
                else if (desc.Contains("netflix") || desc.Contains("spotify") || desc.Contains("assinatura"))
                    t.Category = "Assinaturas";
                else
                    t.Category = "Outros";
            }


            return transactions.OrderByDescending(t => t.Date).ToList();
        }


        // Gera um perfil financeiro a partir das transações categorizadas
        public UserFinancialProfile BuildUserFinancialProfile()
        {
            var categorized = CategorizeTransactions();
            var totalIncome = categorized.Where(c => c.Category == "Renda" || c.Type == "credit").Sum(c => c.Amount);
            var totalExpenses = categorized.Where(c => c.Category != "Renda" && c.Type == "debit").Sum(c => c.Amount);


            return new UserFinancialProfile
            {
                MonthlyIncome = totalIncome,
                TotalExpenses = totalExpenses,
                Month = DateTime.Now.Month,
                Year = DateTime.Now.Year
            };
        }


        // Mock de geração de insight (pode ser substituído por chamada real a um LLM)
        public string GenerateFinancialInsight()
        {
            var profile = BuildUserFinancialProfile();
            var rate = profile.SavingsRate; // 0..1


            if (profile.MonthlyIncome == 0)
                return "Não foram encontradas receitas no período. Verifique suas entradas.";


            if (rate < 0.05m)
                return $"Atenção: sua taxa de poupança em {profile.Month}/{profile.Year} é muito baixa ({Math.Round(rate * 100, 1)}%). Avalie cortes em gastos não essenciais.";
            else if (rate < 0.15m)
                return $"Cuidado: sua taxa de poupança é moderada ({Math.Round(rate * 100, 1)}%). Tente aumentar sua reserva para emergências.";
            else if (rate < 0.30m)
                return $"Boa: sua taxa de poupança está saudável ({Math.Round(rate * 100, 1)}%). Considere começar investimentos de baixo risco.";
            else
                return $"Ótimo: você tem excelente taxa de poupança ({Math.Round(rate * 100, 1)}%). Avalie diversificar em investimentos e metas de longo prazo.";
        }
    }
}