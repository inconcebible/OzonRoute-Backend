using DefaultSite.DTO;
using FluentValidation;

public class UpdatePriceRequestValidator : AbstractValidator<UpdateProductPriceRequest>
{
    public UpdatePriceRequestValidator()
    {
        RuleFor(x=> x.Price).GreaterThan(0).WithMessage("Цена должна быть больше 0");
    }
}