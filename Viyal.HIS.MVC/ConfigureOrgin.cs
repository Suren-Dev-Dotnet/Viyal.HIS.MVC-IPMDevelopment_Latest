namespace Viyal.HIS.MVC
{
    public class Orgins
    {
        public string? Host { get; set; }
        public bool UseHttp { get; set; } = false;
    }

    public static class ConfigureOrgin
    {
        public const string PolicyAllowed = nameof(PolicyAllowed);
        public const string SectionName = "orgins";
        public const string SectionAllowed = $"{SectionName}:allowd";

        public static void ConfigureOrigins(this IServiceCollection services, IConfiguration configuration)
        {
            var allowedOrigins = configuration.GetSection(SectionAllowed).Get<Orgins[]>();

            if (allowedOrigins == null) return;

            var expandedOrigins = new List<string>();

            foreach (var item in allowedOrigins)
            {
                if (item.UseHttp)
                {
                    expandedOrigins.Add("http://" + item.Host);
                }
                expandedOrigins.Add("https://" + item.Host);
            }

            services.AddCors(o => o.AddPolicy("PolicyAllowed", builder =>
            {
                builder.WithOrigins(expandedOrigins.ToArray()) // Convert list to array
                       .AllowAnyHeader()
                       .AllowAnyMethod()
                       .AllowCredentials();
                       //.WithExposedHeaders("Content-Disposition"); // Expose the Content-Disposition header
            }));
        }
    }

}
