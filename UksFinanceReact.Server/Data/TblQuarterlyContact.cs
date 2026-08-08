using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblQuarterlyContact
{
    public int ContactId { get; set; }

    public int? CustomerId { get; set; }

    public string? MobileNo { get; set; }

    public bool? IsPrimaryContact { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual TblQuarterlyCustomer? Customer { get; set; }

    public virtual ICollection<TblQuarterlyMassageLog> TblQuarterlyMassageLogs { get; set; } = new List<TblQuarterlyMassageLog>();
}
