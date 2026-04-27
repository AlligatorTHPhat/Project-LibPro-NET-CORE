using FluentValidation;
using LibraryApplication.DTOs;
using System;

namespace LibraryApplication.Validators
{
    public class CreateBookRequestValidator : AbstractValidator<CreateBookRequest>
    {
        public CreateBookRequestValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Tiêu đề sách không được để trống.")
                .MaximumLength(200).WithMessage("Tiêu đề không được vượt quá 200 ký tự.");

            RuleFor(x => x.Author)
                .NotEmpty().WithMessage("Tên tác giả không được để trống.");

            RuleFor(x => x.Isbn)
                .NotEmpty().WithMessage("Mã ISBN không được để trống.")
                // Kiểm tra định dạng cơ bản trước khi đẩy xuống Domain xử lý sâu hơn
                .Matches(@"^(?:\d{10}|\d{13})$").WithMessage("ISBN phải là chuỗi 10 hoặc 13 chữ số.");

            RuleFor(x => x.PublishYear)
                .InclusiveBetween(1000, DateTime.Now.Year)
                .WithMessage($"Năm xuất bản phải từ năm 1000 đến {DateTime.Now.Year}.");

            RuleFor(x => x.CategoryId)
                .NotEmpty().WithMessage("Vui lòng chọn thể loại cho sách.");

            RuleFor(x => x.PublisherId)
                .NotEmpty().WithMessage("Vui lòng chọn nhà xuất bản.");
        }
    }
}