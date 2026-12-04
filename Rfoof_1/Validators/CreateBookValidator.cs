using FluentValidation;
using Rfoof_1.Dtos.Book;

namespace Rfoof_1.Validators
{
    public class CreateBookValidator : AbstractValidator<BookRequestDto>
    {
        public CreateBookValidator()
        {
            RuleFor(b => b.Title)
                .NotEmpty().WithMessage("اسم الكتاب مطلوب")
                .MinimumLength(2).WithMessage("اسم الكتاب لازم يكون حرفين على الأقل")
                .MaximumLength(150).WithMessage("اسم الكتاب طويل جداً");

            RuleFor(b => b.Price)
                .GreaterThan(0).WithMessage("السعر لازم يكون أكبر من 0");

            RuleFor(b => b.AuthorId)
                .GreaterThan(0).WithMessage("لازم تختاري مؤلف صحيح");

            RuleFor(b => b.CategoryId)
                .GreaterThan(0).WithMessage("لازم تختاري تصنيف صحيح");
        }
    }
}