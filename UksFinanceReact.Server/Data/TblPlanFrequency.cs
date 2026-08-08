using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblPlanFrequency
{
    public int Id { get; set; }

    public string? Frequency { get; set; }

    public short? Status { get; set; }

    public virtual ICollection<TblPlanCreation> TblPlanCreations { get; set; } = new List<TblPlanCreation>();
}
