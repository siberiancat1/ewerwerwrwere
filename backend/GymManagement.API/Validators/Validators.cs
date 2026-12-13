using FluentValidation;
using GymManagement.API.DTOs;

namespace GymManagement.API.Validators;

public class CreateClientValidator : AbstractValidator<CreateClientDto>
{
    public CreateClientValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("ФИО обязательно")
            .MaximumLength(200).WithMessage("ФИО не должно превышать 200 символов");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефон обязателен")
            .MaximumLength(20).WithMessage("Телефон не должен превышать 20 символов");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Некорректный формат email")
            .MaximumLength(100).WithMessage("Email не должен превышать 100 символов");
    }
}

public class UpdateClientValidator : AbstractValidator<UpdateClientDto>
{
    public UpdateClientValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("ФИО обязательно")
            .MaximumLength(200).WithMessage("ФИО не должно превышать 200 символов");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Телефон обязателен")
            .MaximumLength(20).WithMessage("Телефон не должен превышать 20 символов");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email обязателен")
            .EmailAddress().WithMessage("Некорректный формат email")
            .MaximumLength(100).WithMessage("Email не должен превышать 100 символов");
    }
}

public class CreateMembershipValidator : AbstractValidator<CreateMembershipDto>
{
    public CreateMembershipValidator()
    {
        RuleFor(x => x.ClientId)
            .NotEmpty().WithMessage("ID клиента обязателен");

        RuleFor(x => x.StartDate)
            .NotEmpty().WithMessage("Дата начала обязательна");

        RuleFor(x => x.TotalVisits)
            .GreaterThanOrEqualTo(0).WithMessage("Количество посещений не может быть отрицательным");
    }
}

public class RenewMembershipValidator : AbstractValidator<RenewMembershipDto>
{
    public RenewMembershipValidator()
    {
        RuleFor(x => x.MembershipId)
            .NotEmpty().WithMessage("ID абонемента обязателен");

        RuleFor(x => x.NewEndDate)
            .NotEmpty().WithMessage("Новая дата окончания обязательна")
            .GreaterThan(DateTime.UtcNow.Date).WithMessage("Дата окончания должна быть в будущем");

        RuleFor(x => x.AdditionalVisits)
            .GreaterThanOrEqualTo(0).WithMessage("Дополнительные посещения не могут быть отрицательными");
    }
}

public class CreateVisitValidator : AbstractValidator<CreateVisitDto>
{
    public CreateVisitValidator()
    {
        RuleFor(x => x.MembershipId)
            .NotEmpty().WithMessage("ID абонемента обязателен");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("ID пользователя обязателен");
    }
}
