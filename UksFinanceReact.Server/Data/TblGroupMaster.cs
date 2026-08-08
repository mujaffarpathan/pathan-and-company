using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblGroupMaster
{
    public int Id { get; set; }

    public string? GroupName { get; set; }

    public DateTime? CreatedDate { get; set; }

    public short? Status { get; set; }

    public virtual ICollection<TblEnquiryMaster> TblEnquiryMasters { get; set; } = new List<TblEnquiryMaster>();
}
