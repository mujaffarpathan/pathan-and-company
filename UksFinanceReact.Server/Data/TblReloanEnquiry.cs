using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblReloanEnquiry
{
    public int Id { get; set; }

    public int? EnquiryId { get; set; }

    public DateTime? EquiryDate { get; set; }

    public short? Status { get; set; }

    public virtual TblEnquiryMaster? Enquiry { get; set; }
}
