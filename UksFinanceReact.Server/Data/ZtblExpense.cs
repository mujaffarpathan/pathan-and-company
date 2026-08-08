using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class ZtblExpense
{
    public int Id { get; set; }

    public DateTime? Date { get; set; }

    public int? Status { get; set; }

    public string? Name { get; set; }

    public double? Amount { get; set; }

    public string? Description { get; set; }
}
