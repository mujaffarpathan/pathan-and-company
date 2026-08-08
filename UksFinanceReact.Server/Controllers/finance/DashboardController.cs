using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UksFinanceReact.Server.Data;

namespace UksFinanceReact.Server.Controllers.finance
{
    [Route("api/")]
    [ApiController]
    public class DashboardController(FinanceContext db) : ControllerBase
    {
        public class DashboardStatsDto
        {
            public int TotalMonthlyCustomer { get; set; }
            public int TotalQuarterlyCustomer { get; set; }
            public int TotalYearlyCustomer { get; set; }

            public int TotalInComService { get; set; }
            //public double TotalDisburce { get; set; }
            //public double TotalRecoverd { get; set; }
            //public double TotalPending { get; set; }
            //public double TotalExpenses { get; set; }
        }
        [HttpGet("stat")]
        public object StateGet()
        {
            int totalMonthlyCustomer, totalQuarterlyCustomer, totalYearlyCustomer;
            try { totalMonthlyCustomer = db.TblMonthlyCustomers.Count(); } catch { totalMonthlyCustomer = 0; }
            try { totalQuarterlyCustomer = db.TblQuarterlyCustomers.Count(); } catch { totalQuarterlyCustomer = 0; }
            try { totalYearlyCustomer = db.TblYearlyCustomers.Count(); } catch { totalYearlyCustomer = 0; }
          //  try { totalInComService = db.TblServiceRequests.Where(x => x.Status == 0).Count(); } catch { totalInComService = 0; }

            var stat = new DashboardStatsDto
            {
                TotalMonthlyCustomer = totalMonthlyCustomer,
                TotalQuarterlyCustomer = totalQuarterlyCustomer,
                TotalYearlyCustomer = totalYearlyCustomer,
              
            };
            return Ok(stat);
        }
    }
}
