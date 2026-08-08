using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblPymentMode
{
    public int Id { get; set; }

    public int? LoanDisbursementId { get; set; }

    public string? PymentMode { get; set; }

    public string? ChequeNo { get; set; }

    public string? ChequeDate { get; set; }

    public string? Micrcode { get; set; }

    public string? TransactionId { get; set; }

    public virtual TblLoanDisbursement? LoanDisbursement { get; set; }
}
