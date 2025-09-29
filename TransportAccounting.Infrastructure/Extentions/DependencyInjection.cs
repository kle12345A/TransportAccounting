using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TransportAccounting.Application.Interface.Base;
using TransportAccounting.Application.Interface.Repository;
using TransportAccounting.Application.Interface.Service;
using TransportAccounting.Infrastructure.Implement.Base;
using TransportAccounting.Infrastructure.Implement.Repository;
using TransportAccounting.Infrastructure.Implement.Service;

namespace TransportAccounting.Infrastructure.Extentions
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Base
            services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
            services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));

            // User
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();

            // Staff
            services.AddScoped<IStaffRepository, StaffRepository>();
            services.AddScoped<IStaffService, StaffService>();

            // Bus
            services.AddScoped<IBusRepository, BusRepository>();
            services.AddScoped<IBusService, BusService>();

            // Route
            services.AddScoped<IRouteRepository, RouteRepository>();
            services.AddScoped<IRouteService, RouteService>();

            // Trip
            services.AddScoped<ITripRepository, TripRepository>();
            services.AddScoped<ITripService, TripService>();

            // TripAssignment
            services.AddScoped<ITripAssignmentRepository, TripAssignmentRepository>();
            services.AddScoped<ITripAssignmentService, TripAssignmentService>();

            // Ticket
            services.AddScoped<ITicketRepository, TicketRepository>();
            services.AddScoped<ITicketService, TicketService>();

            // Revenue
            services.AddScoped<IRevenueRepository, RevenueRepository>();
            services.AddScoped<IRevenueService, RevenueService>();

            // Expense
            services.AddScoped<IExpensesRepository, ExpensesRepository>();
            services.AddScoped<IExpensesService, ExpensesService>();

            // Payment
            services.AddScoped<IPaymentsRepository, PaymentsRepository>();
            services.AddScoped<IPaymentService, PaymentsService>();

            // Salary
            services.AddScoped<ISalaryRepository, SalaryRepository>();
            services.AddScoped<ISalaryService, SalaryService>();

            // AccountingEntry
            services.AddScoped<IAccountingEntryRepository, AccountingEntryRepository>();
            services.AddScoped<IAccountingEntryService, AccountingEntryService>();

            // AuditLog
            services.AddScoped<IAuditLogRepository, AuditLogRepository>();
            services.AddScoped<IAuditLogService, AuditLogService>();

            return services;
        }
    }
}
