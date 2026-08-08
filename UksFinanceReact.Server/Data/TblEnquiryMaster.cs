using System;
using System.Collections.Generic;

namespace UksFinanceReact.Server.Data;

public partial class TblEnquiryMaster
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Mobile { get; set; }

    public string? Address { get; set; }

    public short? IsLeader { get; set; }

    public DateTime? Date { get; set; }

    public short? Status { get; set; }

    public int? GroupId { get; set; }

    public int? AgentId { get; set; }

    public int? AreaId { get; set; }

    public double? Lat { get; set; }

    public double? Lng { get; set; }

    public virtual TblAgent? Agent { get; set; }

    public virtual TblAreaMaster? Area { get; set; }

    public virtual TblGroupMaster? Group { get; set; }

    public virtual ICollection<TblBankDetail> TblBankDetails { get; set; } = new List<TblBankDetail>();

    public virtual ICollection<TblCollection> TblCollections { get; set; } = new List<TblCollection>();

    public virtual ICollection<TblDocumentMaster> TblDocumentMasters { get; set; } = new List<TblDocumentMaster>();

    public virtual ICollection<TblFullEnquiryDetail> TblFullEnquiryDetails { get; set; } = new List<TblFullEnquiryDetail>();

    public virtual ICollection<TblGuarantorMaster> TblGuarantorMasters { get; set; } = new List<TblGuarantorMaster>();

    public virtual ICollection<TblLoanDisbursement> TblLoanDisbursements { get; set; } = new List<TblLoanDisbursement>();

    public virtual ICollection<TblLoanInstallment> TblLoanInstallments { get; set; } = new List<TblLoanInstallment>();

    public virtual ICollection<TblReloanEnquiry> TblReloanEnquiries { get; set; } = new List<TblReloanEnquiry>();

    public virtual ICollection<TblWalletBalance> TblWalletBalanceFromMemberNavigations { get; set; } = new List<TblWalletBalance>();

    public virtual ICollection<TblWalletBalance> TblWalletBalanceToMemberNavigations { get; set; } = new List<TblWalletBalance>();
}
