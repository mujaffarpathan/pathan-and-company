using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblAgentMsg
{
    public int Id { get; set; }

    public DateTime? Date { get; set; }

    public short? Status { get; set; }

    public string? Msg { get; set; }

    public int? AgentId { get; set; }

    public virtual TblAgent? Agent { get; set; }
}
