using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblExpenseMaster
{
    public int ExpenseId { get; set; }

    public string? ExpenseName { get; set; }

    public virtual ICollection<TblExpenseTran> TblExpenseTrans { get; set; } = new List<TblExpenseTran>();
}
