using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblFullEnquiryDetail
{
    public int Id { get; set; }

    public int? EnquiryMasterId { get; set; }

    public string? Reason { get; set; }

    public string? RelativeMobileNo { get; set; }

    public string? ReturnInstallment { get; set; }

    public string? OtherLoan { get; set; }

    public double? CibilScore { get; set; }

    public string? FamilyIncome { get; set; }

    public string? YearlyIncome { get; set; }

    public bool? OwnHouse { get; set; }

    public bool? OwnBusiness { get; set; }

    public string? TotalCapital { get; set; }

    public virtual TblEnquiryMaster? EnquiryMaster { get; set; }
}
