using DefaultSite.DTO;
using FluentValidation;

namespace DefaultSite.Validators;

public class FilterRequestValidator : AbstractValidator<FilterProductsRequest>
{
    public FilterRequestValidator()
    {
        RuleFor(x => x.Page).GreaterThan(0).WithMessage("Отступ должен быть больше 0");
        RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("Размер выборки должен быть больше 0");
    }
}