using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblWalletBalance
{
    public int Id { get; set; }

    public int? FromMember { get; set; }

    public int? ToMember { get; set; }

    public DateTime? Date { get; set; }

    public double? Amt { get; set; }

    public virtual TblEnquiryMaster? FromMemberNavigation { get; set; }

    public virtual TblEnquiryMaster? ToMemberNavigation { get; set; }
}
