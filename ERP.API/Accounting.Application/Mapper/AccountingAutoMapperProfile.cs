using Accounting.Application.Commands.AccountsHeadTypes;
using Accounting.Application.Commands.AccountsSubHeadTypes;
using Accounting.Application.Commands.FinancialYear;
using Accounting.Application.Commands.TransactionHead;
using Accounting.Application.DTOs.Requests;
using Accounting.Application.DTOs.Responses;
using AutoMapper;
using Base.Domain.Entities.Accounting;

namespace Accounting.Application.Mapper;

public class AccountingAutoMapperProfile : Profile
{
    public AccountingAutoMapperProfile()
    {
        CreateMap<AccountHeadTypes, AccountHeadTypesResponse>();
        CreateMap<CreateAccountsHeadTypesCommand, AccountHeadTypes>();
        CreateMap<UpdateAccountsHeadTypeCommand, AccountHeadTypes>();

        CreateMap<AccountSubHeadTypes, AccountSubHeadTypesResponse>()
            .ForMember(
                dest => dest.AccountHeadTypeName,
                opt =>
                    opt.MapFrom(src =>
                        src.AccountHeadTypes != null
                            ? src.AccountHeadTypes.AccountHeadTypeName
                            : null
                    )
            );
        CreateMap<CreateAccountsSubHeadTypesCommand, AccountSubHeadTypes>();
        CreateMap<UpdateAccountsSubHeadTypeCommand, AccountSubHeadTypes>();

        CreateMap<FinancialYear, FinancialYearResponse>();
        CreateMap<CreateFinancialYearCommand, FinancialYear>();
        CreateMap<UpdateFinancialYearCommand, FinancialYear>();

        CreateMap<TransactionHead, TransactionHeadResponse>()
            .ForMember(
                dest => dest.AccountHeadTypeName,
                opt =>
                    opt.MapFrom(src =>
                        src.AccountHeadTypes != null
                            ? src.AccountHeadTypes.AccountHeadTypeName
                            : null
                    )
            )
            .ForMember(
                dest => dest.AccountSubHeadTypeName,
                opt =>
                    opt.MapFrom(src =>
                        src.AccountSubHeadTypes != null
                            ? src.AccountSubHeadTypes.AccountSubHeadTypeName
                            : null
                    )
            );
        CreateMap<CreateTransactionHeadCommand, TransactionHead>();
        CreateMap<UpdateTransactionHeadCommand, TransactionHead>();

        CreateMap<FASTransaction, TransactionRequest>()
            .ForMember(
                dest => dest.TransactionHeadId,
                opt => opt.MapFrom(src => src.TransactionHeadId)
            )
            .ForMember(
                dest => dest.TransactionHeadName,
                opt => opt.MapFrom(src => src.TransactionHead.TransactionHeadName)
            )
            .ForMember(dest => dest.PaymentTransactionId, opt => opt.MapFrom(src => src.EntityId));

        CreateMap<TransactionRequest, FASTransaction>()
            .ForMember(
                dest => dest.TransactionHeadId,
                opt => opt.MapFrom(src => src.TransactionHeadId)
            )
            .ForMember(
                dest => dest.PaymentTransactionId,
                opt => opt.MapFrom(src => src.PaymentTransactionId)
            );

        //CreateMap<CRCommand, Transaction>();
        //CreateMap<DRCommand, Transaction>();
        //CreateMap<JVCommand, Transaction>();
    }
}
