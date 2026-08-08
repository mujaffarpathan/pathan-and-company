using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblBankDetail
{
    public int Id { get; set; }

    public string? AccountHolderName { get; set; }

    public string? BankName { get; set; }

    public string? Branch { get; set; }

    public string? AccountNumber { get; set; }

    public string? Ifsc { get; set; }

    public string? Upi { get; set; }

    public string? Notes { get; set; }

    public int? EnquiryId { get; set; }

    public string? PassbookPhoto { get; set; }

    public virtual TblEnquiryMaster? Enquiry { get; set; }
}
