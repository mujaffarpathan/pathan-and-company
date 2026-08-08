using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblDocumentMaster
{
    public int Id { get; set; }

    public string? AdharNo { get; set; }

    public string? PanNo { get; set; }

    public string? AdharPhoto { get; set; }

    public string? PanPhoto { get; set; }

    public DateTime? EntryDate { get; set; }

    public string? SignPhoto { get; set; }

    public string? MemberPhoto { get; set; }

    public int? EnquiryMasterId { get; set; }

    public virtual TblEnquiryMaster? EnquiryMaster { get; set; }
}
