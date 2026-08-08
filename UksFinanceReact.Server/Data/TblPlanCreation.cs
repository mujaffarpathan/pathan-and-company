using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblPlanCreation
{
    public int Id { get; set; }

    public DateTime? Date { get; set; }

    public short? Status { get; set; }

    public string? Name { get; set; }

    public double? Amount { get; set; }

    public double? Installation { get; set; }

    public int? Duration { get; set; }

    public double? Interest { get; set; }

    public int? Frequency { get; set; }

    public double? ProcessingFee { get; set; }

    public virtual TblPlanFrequency? FrequencyNavigation { get; set; }

    public virtual ICollection<TblLoanDisbursement> TblLoanDisbursements { get; set; } = new List<TblLoanDisbursement>();
}
