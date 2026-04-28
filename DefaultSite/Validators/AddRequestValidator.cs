using DefaultSite.DTO;
using FluentValidation;

public class AddRequestValidator : AbstractValidator<AddProductRequest>
{
    public AddRequestValidator()
    {
        RuleFor(x => x.Name).NotNull().NotEmpty().WithMessage("Пожалуйста укажите наименование товара");
        RuleFor(x => x.Price).GreaterThan(0).WithMessage("Цена должна быть больше 0");
        RuleFor(x => x.Weight).GreaterThan(0).WithMessage("Вес должен быть больше 0");
    }
}