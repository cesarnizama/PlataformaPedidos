
using FluentValidation;

namespace Payment.Application.Handlers.Payments.Commands.CreatePayment;
public class CreatePaymentCommandValidator : AbstractValidator<CreatePaymentCommand>
{
    public CreatePaymentCommandValidator()
    {
        //RuleFor(x => x.Amount).GreaterThan;
    }


}
