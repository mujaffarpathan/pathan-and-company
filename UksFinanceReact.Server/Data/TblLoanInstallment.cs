using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblLoanInstallment
{
    public int Id { get; set; }

    public int? LoanDisbursementId { get; set; }

    public double? InstallmentAmount { get; set; }

    public DateTime? InstallmentDate { get; set; }

    public DateTime? PaidDate { get; set; }

    public short? Status { get; set; }

    public int? CustomerId { get; set; }

    public virtual TblEnquiryMaster? Customer { get; set; }

    public virtual TblLoanDisbursement? LoanDisbursement { get; set; }
}
