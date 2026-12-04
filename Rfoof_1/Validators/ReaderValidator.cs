using FluentValidation;
using Rfoof_1.Dtos;

namespace Rfoof_1.Validators
{
    public class ReaderValidator : AbstractValidator<ReaderDto>
    {
        public ReaderValidator()
        {
            RuleFor(r => r.Name)
                .NotEmpty().WithMessage("اسم القارئ مطلوب")
                .MinimumLength(2).WithMessage("اسم القارئ لازم يكون حرفين على الأقل")
                .MaximumLength(100).WithMessage("اسم القارئ طويل جداً");
        }
    }
}