
using AutoMapper;
using Fintcs.API.Entities;
using Fintcs.API.DTOs;

namespace Fintcs.API.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        // Society mappings
        CreateMap<Society, SocietyDto>();
        CreateMap<CreateSocietyDto, Society>();
        CreateMap<UpdateSocietyDto, Society>();

        // User mappings
        CreateMap<AppUser, UserDto>()
            .ForMember(dest => dest.SocietyName, opt => opt.MapFrom(src => src.Society != null ? src.Society.Name : null));
        CreateMap<CreateUserDto, AppUser>();
        CreateMap<UpdateUserDto, AppUser>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore()); // Handle password separately

        // Member mappings
        CreateMap<Member, MemberDto>()
            .ForMember(dest => dest.SocietyName, opt => opt.MapFrom(src => src.Society.Name));
        CreateMap<CreateMemberDto, Member>();
        CreateMap<UpdateMemberDto, Member>();

        // Loan mappings
        CreateMap<Loan, LoanDto>()
            .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
            .ForMember(dest => dest.MemberNo, opt => opt.MapFrom(src => src.Member.MemNo))
            .ForMember(dest => dest.LoanTypeName, opt => opt.MapFrom(src => src.LoanType.Name))
            .ForMember(dest => dest.SocietyName, opt => opt.MapFrom(src => src.Society.Name));
        CreateMap<CreateLoanDto, Loan>()
            .ForMember(dest => dest.OutstandingAmount, opt => opt.MapFrom(src => src.Amount));
        CreateMap<UpdateLoanDto, Loan>();

        // Voucher mappings
        CreateMap<Voucher, VoucherDto>()
            .ForMember(dest => dest.SocietyName, opt => opt.MapFrom(src => src.Society.Name))
            .ForMember(dest => dest.VoucherTypeName, opt => opt.MapFrom(src => src.VoucherType.Name))
            .ForMember(dest => dest.MonthName, opt => opt.MapFrom(src => src.Month.Name))
            .ForMember(dest => dest.YearValue, opt => opt.MapFrom(src => src.Year.Value));
        CreateMap<CreateVoucherDto, Voucher>();
        CreateMap<UpdateVoucherDto, Voucher>();

        CreateMap<VoucherLine, VoucherLineDto>();
        CreateMap<CreateVoucherLineDto, VoucherLine>();
        CreateMap<UpdateVoucherLineDto, VoucherLine>();

        // Monthly Demand mappings
        CreateMap<MonthlyDemandHeader, MonthlyDemandDto>()
            .ForMember(dest => dest.SocietyName, opt => opt.MapFrom(src => src.Society.Name))
            .ForMember(dest => dest.MonthName, opt => opt.MapFrom(src => src.Month.Name))
            .ForMember(dest => dest.YearValue, opt => opt.MapFrom(src => src.Year.Value));
        CreateMap<CreateMonthlyDemandDto, MonthlyDemandHeader>();
        CreateMap<UpdateMonthlyDemandDto, MonthlyDemandHeader>();

        CreateMap<MonthlyDemandRow, MonthlyDemandRowDto>();
        CreateMap<CreateMonthlyDemandRowDto, MonthlyDemandRow>();
        CreateMap<UpdateMonthlyDemandRowDto, MonthlyDemandRow>();

        // Lookup mappings
        CreateMap<LoanType, LookupDto>()
            .ForMember(dest => dest.Value, opt => opt.Ignore());
        CreateMap<Bank, LookupDto>()
            .ForMember(dest => dest.Value, opt => opt.Ignore());
        CreateMap<VoucherType, LookupDto>()
            .ForMember(dest => dest.Value, opt => opt.Ignore());
        CreateMap<Month, LookupDto>()
            .ForMember(dest => dest.Value, opt => opt.Ignore());
        CreateMap<Year, LookupDto>()
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Value.ToString()))
            .ForMember(dest => dest.Value, opt => opt.MapFrom(src => src.Value));
    }
}
