using FluentValidation;
using Rfoof_1.Dtos;

namespace Rfoof_1.Validators
{
    public class AuthorValidator : AbstractValidator<AuthorDto>
    {
        public AuthorValidator()
        {
            RuleFor(a => a.Name)
                .NotEmpty().WithMessage("اسم المؤلف مطلوب")
                .MinimumLength(2).WithMessage("اسم المؤلف لازم يكون حرفين على الأقل")
                .MaximumLength(100).WithMessage("اسم المؤلف طويل جداً");
        }
    }
}