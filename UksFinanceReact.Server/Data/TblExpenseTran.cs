using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblExpenseTran
{
    public int Id { get; set; }

    public int? ExpenseId { get; set; }

    public double? Amount { get; set; }

    public DateOnly? Date { get; set; }

    public string? Narration { get; set; }

    public virtual TblExpenseMaster? Expense { get; set; }
}
