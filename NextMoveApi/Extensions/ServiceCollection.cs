using NextMoveApi.Interfaces;
using NextMoveApi.Services;

namespace NextMoveApi.Extensions
{
    public static class ServiceCollection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection service)
        {
            service.AddScoped<ITokenService, TokenService>();
            service.AddScoped<IAuthService, AuthService>();
            service.AddScoped<IShortCodeService, ShortCodeService>();
            service.AddScoped<IUrlService, UrlService>();
            service.AddScoped<IAnalyticsService, AnalyticsService>();

            return service;
        }
    }
}
