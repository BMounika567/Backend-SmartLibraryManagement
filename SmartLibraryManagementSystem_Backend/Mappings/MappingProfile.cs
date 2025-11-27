using AutoMapper;
using SmartLibraryManagementSystem_Backend.Models;
using SmartLibraryManagementSystem_Backend.DTOs;
using SmartLibraryManagementSystem_Backend.DTOs.Auth;
using SmartLibraryManagementSystem_Backend.DTOs.Book;
using SmartLibraryManagementSystem_Backend.DTOs.BookCategory;
using SmartLibraryManagementSystem_Backend.DTOs.BookCopy;
using SmartLibraryManagementSystem_Backend.DTOs.BookIssue;
using SmartLibraryManagementSystem_Backend.DTOs.BookReservation;
using SmartLibraryManagementSystem_Backend.DTOs.FinePayment;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation;
using SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration;
using SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings;
namespace SmartLibraryManagementSystem_Backend.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, AuthResponseDto>();
            CreateMap<RegisterDto, User>();
            CreateMap<LibraryMemberRegistrationDto, User>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation.LibrarianRegistrationDto, User>();
            CreateMap<Library, LibraryDto>();
            CreateMap<CreateLibraryDto, Library>();
            CreateMap<UpdateLibraryDto, Library>();
            CreateMap<Book, BookDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : null));
            CreateMap<Book, SimpleBookDto>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.Book.CreateBookDto, Book>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.Book.UpdateBookDto, Book>();
            CreateMap<CreateCategoryDto, BookCategory>();
            CreateMap<BookCategory, BookCategoryDto>();
            CreateMap<CreateBookCategoryDto, BookCategory>();
            CreateMap<UpdateBookCategoryDto, BookCategory>();
            CreateMap<BookCopy, SmartLibraryManagementSystem_Backend.DTOs.BookCopy.BookCopyDto>()
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : null));
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.BookCopy.CreateBookCopyDto, BookCopy>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.BookCopy.UpdateBookCopyDto, BookCopy>();
            CreateMap<BookIssue, BookIssueDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.BookId, opt => opt.MapFrom(src => src.BookCopy != null ? src.BookCopy.BookId : (Guid?)null))
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.BookCopy != null && src.BookCopy.Book != null ? src.BookCopy.Book.Title : null))
                .ForMember(dest => dest.BookAuthor, opt => opt.MapFrom(src => src.BookCopy != null && src.BookCopy.Book != null ? src.BookCopy.Book.Author : null))
                .ForMember(dest => dest.BookISBN, opt => opt.MapFrom(src => src.BookCopy != null && src.BookCopy.Book != null ? src.BookCopy.Book.ISBN : null))
                .ForMember(dest => dest.CopyNumber, opt => opt.MapFrom(src => src.BookCopy != null ? src.BookCopy.CopyNumber : 0));
            CreateMap<CreateBookIssueDto, BookIssue>();
            CreateMap<UpdateBookIssueDto, BookIssue>();
            CreateMap<BookReservation, BookReservationDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.Book != null ? src.Book.Title : null))
                .ForMember(dest => dest.BookAuthor, opt => opt.MapFrom(src => src.Book != null ? src.Book.Author : null))
                .ForMember(dest => dest.BookISBN, opt => opt.MapFrom(src => src.Book != null ? src.Book.ISBN : null));
            CreateMap<CreateBookReservationDto, BookReservation>();
            CreateMap<UpdateBookReservationDto, BookReservation>();
            CreateMap<FinePayment, FinePaymentDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ForMember(dest => dest.UserEmail, opt => opt.MapFrom(src => src.User != null ? src.User.Email : null))
                .ForMember(dest => dest.BookTitle, opt => opt.MapFrom(src => src.BookIssue != null && src.BookIssue.BookCopy != null && src.BookIssue.BookCopy.Book != null ? src.BookIssue.BookCopy.Book.Title : null))
                .ForMember(dest => dest.BookAuthor, opt => opt.MapFrom(src => src.BookIssue != null && src.BookIssue.BookCopy != null && src.BookIssue.BookCopy.Book != null ? src.BookIssue.BookCopy.Book.Author : null));
            CreateMap<CreateFinePaymentDto, FinePayment>();
            CreateMap<UpdateFinePaymentDto, FinePayment>();
            CreateMap<LibrarianInvitation, SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation.LibrarianInvitationDto>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation.CreateLibrarianInvitationDto, LibrarianInvitation>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibrarianInvitation.UpdateLibrarianInvitationDto, LibrarianInvitation>();
            CreateMap<LibraryRegistrationRequest, SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration.LibraryRegistrationResponseDto>()
                .ForMember(dest => dest.ApprovedByName, opt => opt.MapFrom(src => src.ApprovedByUser != null ? src.ApprovedByUser.Name : null));
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration.LibraryRegistrationDto, LibraryRegistrationRequest>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibraryRegistration.UpdateLibraryRegistrationDto, LibraryRegistrationRequest>();
            CreateMap<LibrarySettings, SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings.LibrarySettingsDto>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings.CreateLibrarySettingsDto, LibrarySettings>();
            CreateMap<SmartLibraryManagementSystem_Backend.DTOs.LibrarySettings.UpdateLibrarySettingsDto, LibrarySettings>();
            CreateMap<BookIssue, IssueBookDto>();
            CreateMap<Notification, NotificationDto>();
            CreateMap<Review, ReviewDto>();
            CreateMap<AuditLog, AuditLogDto>();
        }
    }
}