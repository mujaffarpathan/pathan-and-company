using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblAreaMaster
{
    public int Id { get; set; }

    public string? Area { get; set; }

    public virtual ICollection<TblEnquiryMaster> TblEnquiryMasters { get; set; } = new List<TblEnquiryMaster>();
}
