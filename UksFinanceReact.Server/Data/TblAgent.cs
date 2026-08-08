using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblAgent
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Mobile { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string? Email { get; set; }

    public string? Address { get; set; }

    public DateTime? Date { get; set; }

    public short? Status { get; set; }

    public virtual ICollection<TblAgentMsg> TblAgentMsgs { get; set; } = new List<TblAgentMsg>();

    public virtual ICollection<TblEnquiryMaster> TblEnquiryMasters { get; set; } = new List<TblEnquiryMaster>();

    public virtual ICollection<TblLogin> TblLogins { get; set; } = new List<TblLogin>();
}
