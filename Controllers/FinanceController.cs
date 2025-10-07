using Hackathon.Api.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hackathon.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinanceController : ControllerBase
    {
        private readonly InsightService _insightService;


        public FinanceController()
        {
            _insightService = new InsightService();
        }


        [HttpGet("transactions")]
        public IActionResult GetTransactions()
        {
            var result = _insightService.CategorizeTransactions();
            return Ok(result);
        }


        [HttpGet("insight")]
        public IActionResult GetInsight()
        {
            var insight = _insightService.GenerateFinancialInsight();
            return Ok(new { insight });
        }


        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var profile = _insightService.BuildUserFinancialProfile();
            return Ok(profile);
        }
    }
}