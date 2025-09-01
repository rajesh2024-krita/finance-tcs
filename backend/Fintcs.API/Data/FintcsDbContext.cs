
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Entities;

namespace Fintcs.API.Data;

public class FintcsDbContext : DbContext
{
    public FintcsDbContext(DbContextOptions<FintcsDbContext> options) : base(options)
    {
    }

    public DbSet<SuperAdmin> SuperAdmins { get; set; }
    public DbSet<Society> Societies { get; set; }
    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Loan> Loans { get; set; }
    public DbSet<MonthlyDemandHeader> MonthlyDemandHeaders { get; set; }
    public DbSet<MonthlyDemandRow> MonthlyDemandRows { get; set; }
    public DbSet<Voucher> Vouchers { get; set; }
    public DbSet<VoucherLine> VoucherLines { get; set; }
    public DbSet<PendingEdit> PendingEdits { get; set; }
    public DbSet<LoanType> LoanTypes { get; set; }
    public DbSet<Bank> Banks { get; set; }
    public DbSet<VoucherType> VoucherTypes { get; set; }
    public DbSet<Month> Months { get; set; }
    public DbSet<Year> Years { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure relationships and constraints
        modelBuilder.Entity<AppUser>()
            .HasOne(u => u.Society)
            .WithMany(s => s.Users)
            .HasForeignKey(u => u.SocietyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Member>()
            .HasOne(m => m.Society)
            .WithMany(s => s.Members)
            .HasForeignKey(m => m.SocietyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Society)
            .WithMany(s => s.Loans)
            .HasForeignKey(l => l.SocietyId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Loan>()
            .HasOne(l => l.LoanType)
            .WithMany()
            .HasForeignKey(l => l.LoanTypeId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Loan>()
            .HasOne(l => l.Bank)
            .WithMany()
            .HasForeignKey(l => l.BankId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<MonthlyDemandRow>()
            .HasOne(r => r.Header)
            .WithMany(h => h.Rows)
            .HasForeignKey(r => r.HeaderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<VoucherLine>()
            .HasOne(vl => vl.Voucher)
            .WithMany(v => v.Lines)
            .HasForeignKey(vl => vl.VoucherId)
            .OnDelete(DeleteBehavior.Cascade);

        // Configure decimal precision
        modelBuilder.Entity<Society>()
            .Property(s => s.ChBounceChargeAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Member>()
            .Property(m => m.OpeningBalanceValue)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.LoanAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.PrevLoan)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.NetLoan)
            .HasPrecision(18, 2);

        modelBuilder.Entity<Loan>()
            .Property(l => l.InstallmentAmount)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VoucherLine>()
            .Property(vl => vl.Debit)
            .HasPrecision(18, 2);

        modelBuilder.Entity<VoucherLine>()
            .Property(vl => vl.Credit)
            .HasPrecision(18, 2);

        // Create indexes
        modelBuilder.Entity<Member>()
            .HasIndex(m => m.MemNo)
            .IsUnique();

        modelBuilder.Entity<Loan>()
            .HasIndex(l => l.LoanNo)
            .IsUnique();

        modelBuilder.Entity<Voucher>()
            .HasIndex(v => v.VoucherNo)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.EDPNo)
            .IsUnique();

        modelBuilder.Entity<AppUser>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
