using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblCustomer
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public string? Remobile { get; set; }

    public DateTime? Date { get; set; }

    public short? Status { get; set; }

    public int? Agentid { get; set; }

    public int? Groupid { get; set; }

    public virtual TblAgent? Agent { get; set; }

    public virtual TblGroupMaster? Group { get; set; }
}
