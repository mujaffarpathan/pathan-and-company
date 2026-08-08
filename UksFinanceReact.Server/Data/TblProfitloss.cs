using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblProfitloss
{
    public int Id { get; set; }

    public string? FromId { get; set; }

    public string? ToId { get; set; }

    public double? Amount { get; set; }

    public DateTime? Date { get; set; }

    public string? Narration { get; set; }

    public string? Paymentmode { get; set; }

    public string? Cheque { get; set; }

    public DateTime? ChequeDate { get; set; }

    public string? Ifsc { get; set; }

    public string? Micr { get; set; }
}
