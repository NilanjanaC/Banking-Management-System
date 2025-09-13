using CreditCardService.Core.Contracts.Services;
using CreditCardService.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CreditCardService.Core;

public static class ServiceRegister
{
    public static IServiceCollection  AddCoreServiceRegister(this IServiceCollection services)
    {
        // register scope dependency injection for all the services
        services.AddScoped<ICardHolderService, CardHolderService>();
        services.AddScoped<ICreditCardAccountService, CreditCardAccountService>();
        services.AddScoped<ITransactionService , TransactionService>();
        services.AddScoped<IStatementService, StatementService>();
        services.AddScoped<IFeeService , FeeService >();
        services.AddScoped<IPaymentService, PaymentService >();
        return services;
    }
}
