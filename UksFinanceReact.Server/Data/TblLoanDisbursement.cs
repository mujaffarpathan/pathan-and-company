using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblLoanDisbursement
{
    public int Id { get; set; }

    public int? EnquiryMasterId { get; set; }

    public int? PlanId { get; set; }

    public DateTime? Date { get; set; }

    public short? Status { get; set; }

    public double? DisbursedAmount { get; set; }

    public double? InstallmentAmount { get; set; }

    public int? Duration { get; set; }

    public string? Frequency { get; set; }

    public double? ProcessingFee { get; set; }

    public double? Interest { get; set; }

    public DateTime? DisbursedDate { get; set; }

    public short? LoanNilStatus { get; set; }

    public DateTime? LoanNilDate { get; set; }

    public virtual TblEnquiryMaster? EnquiryMaster { get; set; }

    public virtual TblPlanCreation? Plan { get; set; }

    public virtual ICollection<TblLoanInstallment> TblLoanInstallments { get; set; } = new List<TblLoanInstallment>();

    public virtual ICollection<TblPymentMode> TblPymentModes { get; set; } = new List<TblPymentMode>();
}
