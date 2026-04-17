using FullStackOrders.Application.Common.Interfaces;
using FullStackOrders.Application.Orders.Services;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FullStackOrders.Application.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IOrderSubmissionService, OrderSubmissionService>();
            return services;
        }
    }
}
