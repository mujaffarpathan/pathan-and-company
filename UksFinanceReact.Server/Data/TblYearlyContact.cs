using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblYearlyContact
{
    public int ContactId { get; set; }

    public int? CustomerId { get; set; }

    public string? MobileNo { get; set; }

    public bool? IsPrimaryContact { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblYearlyCustomer? Customer { get; set; }

    public virtual ICollection<TblYearlyMassageLog> TblYearlyMassageLogs { get; set; } = new List<TblYearlyMassageLog>();
}
