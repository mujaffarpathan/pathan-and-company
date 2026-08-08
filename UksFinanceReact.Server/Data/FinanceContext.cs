using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace UksFinanceReact.Server.Data;

public partial class FinanceContext : IdentityDbContext<IdentityUser>
{
    public FinanceContext()
    {
    }

    public FinanceContext(DbContextOptions<FinanceContext> options)
        : base(options)
    {
    }

   

    public virtual DbSet<TblMonthlyContact> TblMonthlyContacts { get; set; }

    public virtual DbSet<TblMonthlyCustomer> TblMonthlyCustomers { get; set; }

    public virtual DbSet<TblMonthlyMassageLog> TblMonthlyMassageLogs { get; set; }

    public virtual DbSet<TblNavMenu> TblNavMenus { get; set; }

    public virtual DbSet<TblQuarterlyContact> TblQuarterlyContacts { get; set; }

    public virtual DbSet<TblQuarterlyCustomer> TblQuarterlyCustomers { get; set; }

    public virtual DbSet<TblQuarterlyMassageLog> TblQuarterlyMassageLogs { get; set; }

    public virtual DbSet<TblYearlyContact> TblYearlyContacts { get; set; }

    public virtual DbSet<TblYearlyCustomer> TblYearlyCustomers { get; set; }

    public virtual DbSet<TblYearlyMassageLog> TblYearlyMassageLogs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConnectionStrings:uksMicroFinance");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("dbo");

       

        modelBuilder.Entity<TblMonthlyContact>(entity =>
        {
            entity.HasKey(e => e.ContactId);

            entity.ToTable("tbl_MonthlyContact", "dbo");

            entity.Property(e => e.ContactId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.TblMonthlyContacts)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_tbl_MonthlyContact_tbl_MonthlyCustomer");
        });

        modelBuilder.Entity<TblMonthlyCustomer>(entity =>
        {
            entity.ToTable("tbl_MonthlyCustomer", "dbo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CaseNo)
                .HasMaxLength(50)
                .HasColumnName("caseNo");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .HasColumnName("gstNo");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.PartyName)
                .HasMaxLength(100)
                .HasColumnName("partyName");
        });

        modelBuilder.Entity<TblMonthlyMassageLog>(entity =>
        {
            entity.HasKey(e => e.MessageId);

            entity.ToTable("tbl_MonthlyMassageLog", "dbo");

            entity.Property(e => e.MessageId)
                .ValueGeneratedNever()
                .HasColumnName("MessageID");
            entity.Property(e => e.ApiMessageId).HasColumnName("apiMessageId");
            entity.Property(e => e.ContactId).HasColumnName("ContactID");
            entity.Property(e => e.CustomerId).HasColumnName("customerId");
            entity.Property(e => e.DeliveryStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MessageDate).HasColumnType("datetime");
            entity.Property(e => e.MessageType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.VisitedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Contact).WithMany(p => p.TblMonthlyMassageLogs)
                .HasForeignKey(d => d.ContactId)
                .HasConstraintName("FK_tbl_MonthlyMassageLog_tbl_MonthlyContact");

            entity.HasOne(d => d.Customer).WithMany(p => p.TblMonthlyMassageLogs)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_tbl_MonthlyMassageLog_tbl_MonthlyCustomer");
        });

        modelBuilder.Entity<TblNavMenu>(entity =>
        {
            entity.ToTable("tbl_nav_menu", "dbo");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Icon)
                .HasMaxLength(50)
                .HasColumnName("icon");
            entity.Property(e => e.MenuLevel).HasColumnName("menu_level");
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
            entity.Property(e => e.Pathname)
                .HasMaxLength(50)
                .HasColumnName("pathname");
            entity.Property(e => e.Position).HasColumnName("position");
            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasColumnName("role");
            entity.Property(e => e.Title)
                .HasMaxLength(50)
                .HasColumnName("title");
        });

        modelBuilder.Entity<TblQuarterlyContact>(entity =>
        {
            entity.HasKey(e => e.ContactId);

            entity.ToTable("tbl_QuarterlyContact", "dbo");

            entity.Property(e => e.ContactId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.TblQuarterlyContacts)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_tbl_QuarterlyContact_tbl_QuarterlyCustomer");
        });

        modelBuilder.Entity<TblQuarterlyCustomer>(entity =>
        {
            entity.ToTable("tbl_QuarterlyCustomer", "dbo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CaseNo)
                .HasMaxLength(50)
                .HasColumnName("caseNo");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .HasColumnName("gstNo");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.PartyName)
                .HasMaxLength(100)
                .HasColumnName("partyName");
        });

        modelBuilder.Entity<TblQuarterlyMassageLog>(entity =>
        {
            entity.HasKey(e => e.MessageId);

            entity.ToTable("tbl_QuarterlyMassageLog", "dbo");

            entity.Property(e => e.MessageId)
                .ValueGeneratedNever()
                .HasColumnName("MessageID");
            entity.Property(e => e.ApiMessageId).HasColumnName("apiMessageId");
            entity.Property(e => e.ContactId).HasColumnName("ContactID");
            entity.Property(e => e.CustomerId).HasColumnName("customerId");
            entity.Property(e => e.DeliveryStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MessageDate).HasColumnType("datetime");
            entity.Property(e => e.MessageType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.VisitedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Contact).WithMany(p => p.TblQuarterlyMassageLogs)
                .HasForeignKey(d => d.ContactId)
                .HasConstraintName("FK_tbl_QuarterlyMassageLog_tbl_QuarterlyContact");

            entity.HasOne(d => d.Customer).WithMany(p => p.TblQuarterlyMassageLogs)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_tbl_QuarterlyMassageLog_tbl_QuarterlyCustomer");
        });

        modelBuilder.Entity<TblYearlyContact>(entity =>
        {
            entity.HasKey(e => e.ContactId);

            entity.ToTable("tbl_YearlyContact", "dbo");

            entity.Property(e => e.ContactId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.MobileNo)
                .HasMaxLength(10)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.TblYearlyContacts)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_tbl_YearlyContact_tbl_YearlyCustomer");
        });

        modelBuilder.Entity<TblYearlyCustomer>(entity =>
        {
            entity.ToTable("tbl_YearlyCustomer", "dbo");

            entity.Property(e => e.Id).ValueGeneratedNever();
            entity.Property(e => e.CaseNo)
                .HasMaxLength(50)
                .HasColumnName("caseNo");
            entity.Property(e => e.GstNo)
                .HasMaxLength(20)
                .HasColumnName("gstNo");
            entity.Property(e => e.IsActive).HasColumnName("isActive");
            entity.Property(e => e.PartyName)
                .HasMaxLength(100)
                .HasColumnName("partyName");
        });

        modelBuilder.Entity<TblYearlyMassageLog>(entity =>
        {
            entity.HasKey(e => e.MessageId);

            entity.ToTable("tbl_YearlyMassageLog", "dbo");

            entity.Property(e => e.MessageId)
                .ValueGeneratedNever()
                .HasColumnName("MessageID");
            entity.Property(e => e.ApiMessageId).HasColumnName("apiMessageId");
            entity.Property(e => e.ContactId).HasColumnName("ContactID");
            entity.Property(e => e.CustomerId).HasColumnName("customerId");
            entity.Property(e => e.DeliveryStatus)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.MessageDate).HasColumnType("datetime");
            entity.Property(e => e.MessageType)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.VisitedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Contact).WithMany(p => p.TblYearlyMassageLogs)
                .HasForeignKey(d => d.ContactId)
                .HasConstraintName("FK_tbl_YearlyMassageLog_tbl_YearlyContact");

            entity.HasOne(d => d.Customer).WithMany(p => p.TblYearlyMassageLogs)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_tbl_YearlyMassageLog_tbl_YearlyCustomer");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
