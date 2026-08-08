using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblGuarantorMaster
{
    public int Id { get; set; }

    public int? EnquiryMasterId { get; set; }

    public DateTime? EntryDate { get; set; }

    public virtual TblEnquiryMaster? EnquiryMaster { get; set; }

    public virtual ICollection<TblGuarantorDetail> TblGuarantorDetails { get; set; } = new List<TblGuarantorDetail>();
}
