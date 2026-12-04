using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Rfoof_1.Filters
{
    public class ValidatorFilter<T> : IAsyncActionFilter where T : class
    {
        private readonly IValidator<T> _validator;

        public ValidatorFilter(IValidator<T> validator)
        {
            _validator = validator;
        }

        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // استخراج الـ DTO المبعوت في الـ Request
            var dto = context.ActionArguments.Values.OfType<T>().FirstOrDefault();

            if (dto == null)
            {
                context.Result = new BadRequestObjectResult("البيانات المرسلة غير صحيحة أو فارغة.");
                return;
            }

            // تنفيذ قواعد الـ Validation
            var validationResult = await _validator.ValidateAsync(dto);

            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => new
                {
                    Field = e.PropertyName,
                    Message = e.ErrorMessage
                });

                context.Result = new BadRequestObjectResult(errors);
                return;
            }

            // لو البيانات سليمة، كمّل وادخل جوه الـ Controller
            await next();
        }
    }
}