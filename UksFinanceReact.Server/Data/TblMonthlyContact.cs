using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblMonthlyContact
{
    public int ContactId { get; set; }

    public int? CustomerId { get; set; }

    public string? MobileNo { get; set; }

    public bool? IsPrimaryContact { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblMonthlyCustomer? Customer { get; set; }

    public virtual ICollection<TblMonthlyMassageLog> TblMonthlyMassageLogs { get; set; } = new List<TblMonthlyMassageLog>();
}
