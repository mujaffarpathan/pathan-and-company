using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblLogin
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Password { get; set; } = null!;

    public short Role { get; set; }

    public short? Status { get; set; }

    public DateTime? Date { get; set; }

    public string? ExpoToken { get; set; }

    public int? Agentid { get; set; }

    public virtual TblAgent? Agent { get; set; }
}
