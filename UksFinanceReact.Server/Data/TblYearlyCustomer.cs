using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblYearlyCustomer
{
    public int Id { get; set; }

    public string? CaseNo { get; set; }

    public string? PartyName { get; set; }

    public string? GstNo { get; set; }

    public bool? IsActive { get; set; }

    public virtual ICollection<TblYearlyContact> TblYearlyContacts { get; set; } = new List<TblYearlyContact>();

    public virtual ICollection<TblYearlyMassageLog> TblYearlyMassageLogs { get; set; } = new List<TblYearlyMassageLog>();
}
