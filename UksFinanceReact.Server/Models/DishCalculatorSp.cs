using Microsoft.EntityFrameworkCore;

namespace UksFinanceReact.Server.Models
{
    [Keyless]
    public class DishCalculatorSp
    {
        public required string Name { get; set; }
        public required string Qty { get; set; }
        public required string Unit { get; set; }
		public required string Process { get; set; }
    }
}
