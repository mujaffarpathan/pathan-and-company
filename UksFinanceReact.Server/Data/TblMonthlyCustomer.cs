using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblMonthlyCustomer
{
    public int Id { get; set; }

    public string? CaseNo { get; set; }

    public string? PartyName { get; set; }

    public string? GstNo { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblMonthlyContact> TblMonthlyContacts { get; set; } = new List<TblMonthlyContact>();

    public virtual ICollection<TblMonthlyMassageLog> TblMonthlyMassageLogs { get; set; } = new List<TblMonthlyMassageLog>();
}
