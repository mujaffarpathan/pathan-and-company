using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblYearlyMassageLog
{
    public int MessageId { get; set; }

    public int? ContactId { get; set; }

    public DateTime? MessageDate { get; set; }

    public string? MessageType { get; set; }

    public string? DeliveryStatus { get; set; }

    public bool? IsVisited { get; set; }

    public DateTime? VisitedDate { get; set; }

    public string? ApiMessageId { get; set; }

    public int? CustomerId { get; set; }

    public virtual TblYearlyContact? Contact { get; set; }

    public virtual TblYearlyCustomer? Customer { get; set; }
}
