using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblCollection
{
    public int Id { get; set; }

    public DateTime? Date { get; set; }

    public double? PaidInstallment { get; set; }

    public short? Status { get; set; }

    public int? EnquiryMasterId { get; set; }

    public double? Lat { get; set; }

    public double? Lng { get; set; }

    public virtual TblEnquiryMaster? EnquiryMaster { get; set; }
}
