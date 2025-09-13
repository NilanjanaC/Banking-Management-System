using CreditCardService.Core.Contracts.Infra.Persist;
using CreditCardService.Infra.Persist.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CreditCardService.Infra.Persist
{
    public static class ServiceRegister
    {
        public static IServiceCollection AddCreditCardDbContext(this IServiceCollection services, string connectionString = "Data Source=./creditcard.db")
        {
            services.AddDbContext<CreditCardDbContext>(options =>
                options.UseSqlite(connectionString));
            return services;
        }

        public static IServiceCollection AddPersistServiceRegister(this IServiceCollection services)
        {
            services.AddScoped<ICardHolderRepository, CardHolderRepository>();
            services.AddScoped<ICreditCardAccountRepository, CreditCardAccountRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<IStatementRepository, StatementRepository>();
            services.AddScoped<IPaymentRepository, PaymentRepository>();
            services.AddScoped<IFeeRepository, FeeRepository>();
            return services;
        }

        public static void ApplyMigrations(this IServiceProvider app)
        {
            using (var scope = app.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<CreditCardDbContext>();
                db.Database.Migrate();
            }
        }
    }
}
