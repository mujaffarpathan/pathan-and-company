using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblOpeningBalance
{
    public int Id { get; set; }

    public double? Balance { get; set; }

    public DateTime? Date { get; set; }
}
