using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblNavMenu
{
    public int Id { get; set; }

    public string? Icon { get; set; }

    public string? Pathname { get; set; }

    public string? Title { get; set; }

    public int? MenuLevel { get; set; }

    public int? ParentId { get; set; }

    public string? Role { get; set; }

    public int? Position { get; set; }
}
