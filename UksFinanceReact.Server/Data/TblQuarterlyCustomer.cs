using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblQuarterlyCustomer
{
    public int Id { get; set; }

    public string? CaseNo { get; set; }

    public string? PartyName { get; set; }

    public string? GstNo { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblQuarterlyContact> TblQuarterlyContacts { get; set; } = new List<TblQuarterlyContact>();

    public virtual ICollection<TblQuarterlyMassageLog> TblQuarterlyMassageLogs { get; set; } = new List<TblQuarterlyMassageLog>();
}
