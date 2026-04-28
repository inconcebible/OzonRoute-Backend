using DefaultSite.BLL;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Moq;

namespace xUnitTestProjectTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public CustomWebApplicationFactory()
    {
        HttpMock = new Mock<IHttpClient>(MockBehavior.Loose);
    }

    public Mock<IHttpClient> HttpMock { get; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {

        builder.ConfigureServices(configureServices: services =>
        {
            var descriptor = services
                .SingleOrDefault(item => item.ServiceType == typeof(MyHttpClient));

            services.Remove(descriptor);

            services.AddSingleton(HttpMock.Object);
        });
    }

    protected override void Dispose(bool disposing)
    {
        HttpMock.Reset();
        base.Dispose(disposing);
    }
}
