using DefaultSite;
using DefaultSite.BLL;
using DefaultSite.DAL;
using DefaultSite.Validators;
using FluentValidation;

public class Startup
{
    private readonly IConfiguration _configuration;

    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddSwaggerGen(c=> {
            c.EnableAnnotations();
        });

        services.Configure<DefaultValueConfiguration>(_configuration.GetSection(nameof(DefaultValueConfiguration)));
        
        services.Configure<MyOptions>(op=> {
            op.DefaultName = "teste";
        });

        services.AddGrpc(op=>{
            op.Interceptors.Add<LoggerInterceptor>();
            op.Interceptors.Add<ExceptionInterceptor>();
        });
        
        services.AddGrpcReflection();
        services.AddSingleton<IProductsRepository, ProductsRepository>();
        services.AddSingleton<IHttpClient, MyHttpClient>();
        services.AddSingleton<IHttpClient, MyHttpClient>();
        services.AddSingleton<IProductService, ProductService>();
        services.AddScoped<CurrentMiddleware>();
        
        services.AddValidatorsFromAssemblyContaining<AddRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<UpdatePriceRequestValidator>();
        services.AddValidatorsFromAssemblyContaining<FilterRequestValidator>();

        services.AddHostedService<MyBackgroundService>();
    }


    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        app.UseRouting();
        app.UseMiddleware<LoggerMiddleware>();
        app.UseMiddleware<CurrentMiddleware>();
      
        if (env.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            //app.UseDeveloperExceptionPage(); - если включить то не будет работать переопрделения ошибок в других слоях middleware
        }

        app.UseEndpoints(endpoints =>
        { 
            endpoints.MapControllers(); 
            endpoints.MapGrpcService<GreeterService>();
            //endpoints.MapGrpcReflectionService();
        });
    }
}