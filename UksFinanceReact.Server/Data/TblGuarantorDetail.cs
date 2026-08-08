using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblGuarantorDetail
{
    public int Id { get; set; }

    public int? GuarantorMasterId { get; set; }

    public string? Name { get; set; }

    public string? AdharNo { get; set; }

    public string? PanNo { get; set; }

    public string? Relationship { get; set; }

    public string? Address { get; set; }

    public string? Mobile { get; set; }

    public virtual TblGuarantorMaster? GuarantorMaster { get; set; }
}
