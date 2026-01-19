// ---------------------------------------------------------------
// Copyright (c) Alan Michas
// Developed using the Standard Framework
// ---------------------------------------------------------------

using Microsoft.IdentityModel.Logging;

using Microsoft.AspNetCore.OData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Identity.Web;
using RctDataFeed10.Api.Brokers.DateTimes;
using RctDataFeed10.Api.Brokers.Loggings;
using RctDataFeed10.Api.Brokers.Storages;
using RctDataFeed10.Api.Services.Foundations.Categories;
using RctDataFeed10.Api.Services.Foundations.CompanyCategories;
using RctDataFeed10.Api.Services.Foundations.CompanyTypes;
using RctDataFeed10.Api.Services.Foundations.CustomerBalances;
using RctDataFeed10.Api.Services.Foundations.Customers;
using RctDataFeed10.Api.Services.Foundations.DataFeedUsers;
using RctDataFeed10.Api.Services.Foundations.ExclusionsPerCustomers;
using RctDataFeed10.Api.Services.Foundations.Manufacturers;
using RctDataFeed10.Api.Services.Foundations.People;
using RctDataFeed10.Api.Services.Foundations.Pillars;
using RctDataFeed10.Api.Services.Foundations.ProductLines;
using RctDataFeed10.Api.Services.Foundations.ProductLinesToExcludes;
using RctDataFeed10.Api.Services.Foundations.ProductToExcludePerUserIds;
using RctDataFeed10.Api.Services.Foundations.ProductToExcludes;
using RctDataFeed10.Api.Services.Foundations.RegisteredUsers;
using RctDataFeed10.Api.Services.Foundations.Statuses;
using RctDataFeed10.Api.Services.Foundations.SubCategories;
using RctDataFeed10.Api.Services.Foundations.WarpCategories;
using RctDataFeed10.Api.Services.Foundations.WarpSubCategories;
using RctDataFeed10.Api.Services.Foundations.WarpSubClasses;
using RctDataFeed10.Api.Services.Processing;
using RctDataFeed10.Api.Services.Views;
using WebApplication = Microsoft.AspNetCore.Builder.WebApplication;

namespace RctDataFeed10.Api;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder =
            WebApplication.CreateBuilder(args);

        builder.Services
            .AddControllers()
            .AddOData(options =>
                options
                    .Select()
                    .Filter()
                    .OrderBy()
                    .Expand()
                    .Count()
                    .SetMaxTop(100));


        builder.Services.AddEndpointsApiExplorer();
        
        builder.Services.AddSwaggerGen();

        builder.Services.AddScoped<StorageBroker>();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });

        AddAuthentication(builder.Services, builder.Configuration);

        AddBrokers(builder.Services);
        AddFoundationServices(builder.Services);

        WebApplication webApplication = builder.Build();

        if (webApplication.Environment.IsDevelopment())
        {
            webApplication.UseSwagger();
            webApplication.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "RctDataFeed10.Api v1");
                c.RoutePrefix = string.Empty;
            });

            IdentityModelEventSource.ShowPII = true;
        }

        webApplication.UseHttpsRedirection();
        webApplication.UseRouting();
        webApplication.UseAuthentication();
        webApplication.UseAuthorization();
        webApplication.MapControllers();
        webApplication.UseHttpsRedirection();

        webApplication.Run();
    }

    private static void AddAuthentication(IServiceCollection services, IConfiguration configuration)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme);

        services.AddAuthorization(options =>
        {
            options.AddPolicy("ApiAccess", policy =>
                policy.RequireAssertion(ctx =>
                {
                    // Collect scopes from both possible claim types
                    var scopeValues = new List<string>();

                    var scp = ctx.User.FindFirst("scp")?.Value;
                    if (!string.IsNullOrWhiteSpace(scp))
                        scopeValues.AddRange(scp.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

                    var scpV1 = ctx.User.FindFirst("http://schemas.microsoft.com/identity/claims/scope")?.Value;
                    if (!string.IsNullOrWhiteSpace(scpV1))
                        scopeValues.AddRange(scpV1.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

                    // Collect roles from both possible claim types
                    var roleValues = new List<string>();
                    roleValues.AddRange(ctx.User.FindAll("roles").Select(c => c.Value));
                    roleValues.AddRange(
                        ctx.User.FindAll("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")
                                .SelectMany(v => v.Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)));

                    return scopeValues.Contains("API.Access", StringComparer.OrdinalIgnoreCase)
                        || roleValues.Contains("API.Access", StringComparer.OrdinalIgnoreCase);
                }));
        });

        services.AddMicrosoftIdentityWebApiAuthentication(configuration, "AzureAd")
                .EnableTokenAcquisitionToCallDownstreamApi()
                .AddMicrosoftGraph(configuration.GetSection("Graph"))
                .AddInMemoryTokenCaches();

        services.Configure<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme, options =>
        {
            var clientId = configuration["AzureAd:ClientId"];
            var appIdUri = configuration["AzureAd:AppIdUri"];

            options.TokenValidationParameters.ValidAudiences = new[] { clientId, appIdUri };
            options.MapInboundClaims = false; // keep JWT claim names (e.g., "scp")
        });
    }

    private static void AddBrokers(IServiceCollection services)
    {
        services.AddTransient<IStorageBroker, StorageBroker>();
        services.AddTransient<IDateTimeBroker, DateTimeBroker>();
        services.AddTransient<ILoggingBroker, LoggingBroker>();
    }

    private static void AddFoundationServices(IServiceCollection services)
    {
        services.AddTransient<ICustomerService, CustomerService>();
        services.AddTransient<ICustomerBalanceService, CustomerBalanceService>();
        services.AddTransient<ICategoryService, CategoryService>();
        services.AddTransient<ICompanyCategoryService, CompanyCategoryService>();
        services.AddTransient<ICompanyTypeService, CompanyTypeService>();
        services.AddTransient<IDataFeedUserService, DataFeedUserService>();
        services.AddTransient<IExclusionsPerCustomerService, ExclusionsPerCustomerService>();
        services.AddTransient<IManufacturerService, ManufacturerService>();
        services.AddTransient<IPersonService, PersonService>();
        services.AddTransient<IPillarService, PillarService>();
        services.AddTransient<IProductLineService, ProductLineService>();
        services.AddTransient<IProductLinesToExcludeService, ProductLinesToExcludeService>();
        services.AddTransient<IProductToExcludeService, ProductToExcludeService>();
        services.AddTransient<IProductToExcludePerUserIdService, ProductToExcludePerUserIdService>();
        services.AddTransient<IRegisteredUserService, RegisteredUserService>();
        services.AddTransient<IStatusService, StatusService>();
        services.AddTransient<ISubCategoryService, SubCategoryService>();
        services.AddTransient<IWarpCategoryService, WarpCategoryService>();
        services.AddTransient<IWarpSubCategoryService, WarpSubCategoryService>();
        services.AddTransient<IWarpSubClassService, WarpSubClassService>();

        services.AddTransient<IRegisteredUserViewService, RegisteredUserViewService>();

        services.AddTransient<ICreateWorksheetService, CreateWorksheetService>();
    }
}

