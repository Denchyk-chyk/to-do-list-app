namespace WebApi.Infrastructure;

public static class CorsPolicy
{
    private const string OriginsVariable = "ApiSettings:WebAppUrl";
    private const string MvcCorsPolicyName = "MvcAppPolicy";

    public static string AddMvcCorsPolicy(this WebApplicationBuilder builder)
    {
        _ = builder.Services.AddCors(options =>
        {
            options.AddPolicy(MvcCorsPolicyName, policy =>
            {
                _ = policy.WithOrigins(builder.Configuration[OriginsVariable]!)
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        return MvcCorsPolicyName;
    }
}
