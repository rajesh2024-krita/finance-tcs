
using Microsoft.EntityFrameworkCore;
using Fintcs.API.Entities;
using BCrypt.Net;

namespace Fintcs.API.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(FintcsDbContext context)
    {
        await context.Database.EnsureCreatedAsync();

        // Seed Super Admin
        if (!await context.SuperAdmins.AnyAsync())
        {
            var superAdmin = new SuperAdmin
            {
                Username = "admin",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin"),
                CreatedAt = DateTime.UtcNow
            };
            context.SuperAdmins.Add(superAdmin);
        }

        // Seed Loan Types
        if (!await context.LoanTypes.AnyAsync())
        {
            var loanTypes = new[]
            {
                new LoanType { Name = "General" },
                new LoanType { Name = "Personal" },
                new LoanType { Name = "Housing" },
                new LoanType { Name = "Vehicle" },
                new LoanType { Name = "Education" },
                new LoanType { Name = "Others" }
            };
            context.LoanTypes.AddRange(loanTypes);
        }

        // Seed Banks
        if (!await context.Banks.AnyAsync())
        {
            var banks = new[]
            {
                new Bank { Name = "State Bank of India" },
                new Bank { Name = "HDFC Bank" },
                new Bank { Name = "ICICI Bank" },
                new Bank { Name = "Punjab National Bank" },
                new Bank { Name = "Bank of Baroda" },
                new Bank { Name = "Canara Bank" }
            };
            context.Banks.AddRange(banks);
        }

        // Seed Voucher Types
        if (!await context.VoucherTypes.AnyAsync())
        {
            var voucherTypes = new[]
            {
                new VoucherType { Name = "Payment" },
                new VoucherType { Name = "Receipt" },
                new VoucherType { Name = "Journal" },
                new VoucherType { Name = "Contra" },
                new VoucherType { Name = "Adjustment" },
                new VoucherType { Name = "Others" }
            };
            context.VoucherTypes.AddRange(voucherTypes);
        }

        // Seed Months
        if (!await context.Months.AnyAsync())
        {
            var months = new[]
            {
                new Month { Code = "JAN" },
                new Month { Code = "FEB" },
                new Month { Code = "MAR" },
                new Month { Code = "APR" },
                new Month { Code = "MAY" },
                new Month { Code = "JUN" },
                new Month { Code = "JUL" },
                new Month { Code = "AUG" },
                new Month { Code = "SEP" },
                new Month { Code = "OCT" },
                new Month { Code = "NOV" },
                new Month { Code = "DEC" }
            };
            context.Months.AddRange(months);
        }

        // Seed Years
        if (!await context.Years.AnyAsync())
        {
            var years = new List<Year>();
            for (int year = 2000; year <= 2050; year++)
            {
                years.Add(new Year { Value = year });
            }
            context.Years.AddRange(years);
        }

        await context.SaveChangesAsync();
    }
}
