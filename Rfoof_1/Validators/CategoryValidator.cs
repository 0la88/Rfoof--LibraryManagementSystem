using FluentValidation;
using Rfoof_1.Dtos;

namespace Rfoof_1.Validators
{
    public class CategoryValidator : AbstractValidator<CategoryDto>
    {
        public CategoryValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("اسم التصنيف مطلوب")
                .MinimumLength(2).WithMessage("اسم التصنيف لازم يكون حرفين على الأقل")
                .MaximumLength(50).WithMessage("اسم التصنيف طويل جداً");
        }
    }
}
