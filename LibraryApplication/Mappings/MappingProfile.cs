using AutoMapper;
using LibraryApplication.DTOs;
using LibraryApplication.DTOs.Accounts;
using LibraryApplication.DTOs.Audits;
using LibraryApplication.DTOs.Categories;
using LibraryApplication.DTOs.Loans;
using LibraryApplication.DTOs.Readers;
using LibraryApplication.DTOs.Staffs;
using LibraryDomain.Entities;
using LibraryDomain.Enums;
using LibraryDomain.ValueObjects;

namespace LibraryApplication.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<AuditLog, AuditResponse>();

            CreateMap<Category, CategoryResponse>();

            CreateMap<Book, BookResponse>()
                .ForMember(dest => dest.Isbn, opt => opt.MapFrom(src =>
                    src.Isbn.Value))
                .ForMember(dest => dest.TotalCopies, opt => opt.MapFrom(src =>
                    src.BookItems.Count(bi => !bi.IsDeleted)))
                .ForMember(dest => dest.AvailableCopies, opt => opt.MapFrom(src =>
                    src.BookItems.Count(bi => !bi.IsDeleted && bi.Status == BookStatus.Available)))
                .ForMember(dest => dest.BookItemIds, opt => opt.MapFrom(src =>
                    src.BookItems.Where(bi => !bi.IsDeleted).Select(bi => bi.Id).ToList()));

            CreateMap<CreateBookRequest, Book>()
                .ForMember(dest => dest.Isbn, opt => opt.MapFrom(src => new LibraryDomain.ValueObjects.Isbn(src.Isbn)))
                .ForMember(dest => dest.Id, opt => opt.Ignore());
            CreateMap<UpdateBookRequest, Book>();

            //CreateMap<RegisterRequest, Account>();

            /*CreateMap<RegisterReaderRequest, Account>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());*/

            CreateMap<Account, AccountResponse>();
            CreateMap<RegisterReaderRequest, Reader>()
                .ConstructUsing(src => new Reader(
                    "", src.FullName, Gender.FromValue(src.Gender), src.DateOfBirth,
                    new Address(src.Street, src.Ward, src.District, src.City),
                    src.PhoneNumber, Guid.Empty, src.Type, false
                ));
            CreateMap<Reader, ReaderResponse>()
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src =>
                    src.IsMembershipActive() && !src.IsDeleted))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src =>
                    src.Gender.Value))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src =>
                    $"{src.Address.Street}, {src.Address.Ward}, {src.Address.District}, {src.Address.City}"))
                .ForMember(dest => dest.ReaderTypeName, opt => opt.MapFrom(src =>
                    src.Type.ToString())); 
            CreateMap<CreateReaderRequest, Reader>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => Gender.FromValue(src.Gender)))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address(src.Street, "", "", src.City)));
            CreateMap<UpdateReaderRequest, Reader>();

            /*CreateMap<RegisterStaffRequest, Account>()
                .ForMember(dest => dest.Username, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.PasswordHash, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());*/
            CreateMap<RegisterStaffRequest, Staff>()
                .ConstructUsing(src => new Staff(
                        "", src.FullName, Gender.FromValue(src.Gender), src.DateOfBirth,
                        new Address(src.Street, src.Ward, src.District, src.City),
                        src.PhoneNumber, Guid.Empty, false
                ));
            CreateMap<Staff, StaffResponse>()
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src =>
                    !src.IsDeleted))
                .ForMember(dest => dest.Gender,
                    opt => opt.MapFrom(src => src.Gender.Name))
                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        $"{src.Address.Street}, {src.Address.Ward}, {src.Address.District}, {src.Address.City}"));
            CreateMap<CreateStaffRequest, Staff>();
            CreateMap<UpdateStaffRequest, Staff>();


            CreateMap<Loan, LoanResponse>()
                .ForMember(dest => dest.ReaderName, opt => opt.MapFrom(src =>
                    src.Reader.FullName))
                .ForMember(dest => dest.StaffName, opt => opt.MapFrom(src =>
                    src.IssuedByStaff.FullName))
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src =>
                    src.Details))
                .ForMember(dest => dest.LoanTicketNumber, opt => opt.MapFrom(src =>
                    $"L-{src.LoanDate:yyyyMMdd}-{src.Id.ToString().Substring(0, 4).ToUpper()}"));

            CreateMap<LoanDetail, LoanDetailResponse>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src =>
                    src.BookItem != null ? src.BookItem.Book.Title : "E-Book Content"))
                 .ForMember(dest => dest.Barcode, opt => opt.MapFrom(src =>
                    src.BookItem != null ? src.BookItem.Barcode : "DIGITAL"))
                .ForMember(dest => dest.IsDigital, opt => opt.MapFrom(src =>
                    src.AccessToken != null || src.BookItem == null))
                .ForMember(dest => dest.FineAmount, opt => opt.MapFrom(src =>
                    src.FineAmount.Amount))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src =>
                    src.Status.ToString()));
        }
    }
}