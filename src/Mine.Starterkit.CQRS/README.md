# CQRS with MediatR "how to" Mine way

This package includes only references to MediatR package and some interfaces for better CQRS representation

## What's inside ?

- ICommand derived from IRequest
- IQuery derived from IRequest
- ICommandHandler 
- IQueryHandler

## How to use it ?

See exemple here from Kitkat, it's using MediatR and FluentValidation and nested class for better lisibility
[Example here](https://dev.azure.com/elcia/KitKat/_git/kitkat?path=/App/Mine.Kitkat/Mine.Kitkat.Api.Application/Features/CalculationPrinciples/CreateCalculationPrincipleCommandHandler.cs)

'''
public sealed class CreateCalculationPrincipleCommandHandler
{
    public sealed record Command(
        Guid CompanyId,
        PricingMethod? PricingMethod,
        PriceDefinitionMode? PriceDefinitionMode,
        decimal? PurchaseCoefficient,
        decimal? PurchaseHourlyRate,
        decimal? SaleHourlyRate,
        bool? AllowPriceModification) : ICommand<CalculationPrincipleResult>;

    public sealed class CommandValidator : AbstractValidator<Command>
    {
        public CommandValidator()
        {
            RuleFor(command => command.PricingMethod)
                .NotNull()
                .WithMessage("PricingMethod must be defined.");

            RuleFor(command => command.PriceDefinitionMode)
                .NotNull()
                .WithMessage("PriceDefinitionMode must be defined.");

            RuleFor(command => command.AllowPriceModification)
                .NotNull()
                .WithMessage("AllowPriceModification must be defined.");
        }
    }

    public sealed class Handler(
        ILogger<CreateCalculationPrincipleCommandHandler> logger,
        ICompanyProvider companyProvider,
        ICalculationPrincipleProvider calculationPrincipleProvider) : ICommandHandler<Command, CalculationPrincipleResult>
    {
        public async Task<CalculationPrincipleResult> Handle(Command command, CancellationToken cancellationToken)
        {
            var company = GetCompanyByIdWithCalculationPrinciples(command.CompanyId);
            if (company.CalculationPrinciples.Count != 0)
            {
                logger.LogWarning("Already configured calculation principle for company {CompanyId}", company.Id);
                throw new BusinessRuleViolationException($"Already configured calculation principle for company {company.Id}");
            }

            var createdCalculationPrinciple = await CreateCalculationPrincipleAsync(command);
            return createdCalculationPrinciple.Adapt<CalculationPrincipleResult>();
        }

        private Company GetCompanyByIdWithCalculationPrinciples(Guid companyId)
            => companyProvider.GetByIdWithCalculationPrinciples(companyId)
                ?? throw new EntityNotFoundException(typeof(Company), $"Company {companyId} not found");

        private async Task<CalculationPrinciple> CreateCalculationPrincipleAsync(Command command)
        {
            var calculationPrinciple = CalculationPrinciple.NewCalculationPrinciple(
                command.CompanyId,
                command.PricingMethod!.Value,
                command.PriceDefinitionMode!.Value,
                command.PurchaseCoefficient,
                command.PurchaseHourlyRate,
                command.SaleHourlyRate,
                command.AllowPriceModification!.Value);

            await calculationPrincipleProvider.CreateAsync(calculationPrinciple);
            return calculationPrinciple;
        }
    }
'''