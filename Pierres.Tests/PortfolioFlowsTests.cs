using System.Net;
using System.Text.RegularExpressions;
using Microsoft.Data.Sqlite;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pierres.Models;

namespace Pierres.Tests;

public sealed class PortfolioFlowsTests
{
    [Fact]
    public async Task VisitorsCanBrowseTreats()
    {
        using var site = new TestSite();
        using var client = site.Start();

        var response = await client.GetAsync("/Treats");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("No treats yet", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task VisitorsMustSignInToCreateTreats()
    {
        using var site = new TestSite();
        using var client = site.Start();

        var response = await client.GetAsync("/Treats/Create");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/Account/Login", response.Headers.Location?.AbsolutePath);
    }

    [Fact]
    public async Task RegistrationRejectsWeakPasswords()
    {
        using var site = new TestSite();
        using var client = site.Start();
        var token = await FormToken(client, "/Account/Register");

        var response = await client.PostAsync("/Account/Register", Form(new()
        {
            ["Email"] = $"weak-{Guid.NewGuid():N}@example.test",
            ["Password"] = "weak",
            ["ConfirmPassword"] = "weak",
            ["__RequestVerificationToken"] = token
        }));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Passwords must be at least 12 characters", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task SignedInChangesRequireAntiforgeryToken()
    {
        using var site = new TestSite();
        using var client = site.Start();
        await RegisterUser(client);

        var response = await client.PostAsync("/Treats/Create", Form(new()
        {
            ["Type"] = "Unprotected treat"
        }));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SignedInUserCanCreateTreat()
    {
        using var site = new TestSite();
        using var client = site.Start();
        await RegisterUser(client);
        int flavorId;
        using (var scope = site.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PierresContext>();
            var flavor = new Flavor { Type = "Lemon" };
            db.Flavors.Add(flavor);
            db.SaveChanges();
            flavorId = flavor.FlavorId;
        }
        var form = await client.GetStringAsync("/Treats/Create");
        Assert.Contains("Lemon", form);
        var token = await FormToken(client, "/Treats/Create");

        var response = await client.PostAsync("/Treats/Create", Form(new()
        {
            ["Type"] = "Lemon tart",
            ["FlavorId"] = flavorId.ToString(),
            ["Price"] = "4.50",
            ["ImageUrl"] = "https://example.com/lemon-tart.jpg",
            ["Ingredients"] = "Lemons, flour, eggs",
            ["__RequestVerificationToken"] = token
        }));
        var listing = await client.GetStringAsync("/Treats");

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("Lemon tart", listing);
        Assert.Contains("Lemon</small>", listing);
        Assert.Contains("lemon-tart.jpg", listing);

        int treatId;
        using (var scope = site.Services.CreateScope())
        {
            var saved = scope.ServiceProvider.GetRequiredService<PierresContext>()
                .Treats.Single(treat => treat.Type == "Lemon tart");
            treatId = saved.TreatId;
            Assert.Equal("Lemons, flour, eggs", saved.Ingredients);
            Assert.Equal("https://example.com/lemon-tart.jpg", saved.ImageUrl);
        }

        using var guest = site.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        var publicDetails = await guest.GetStringAsync($"/Treats/Details/{treatId}");
        Assert.Contains("Lemons, flour, eggs", publicDetails);
        Assert.Contains("https://example.com/lemon-tart.jpg", publicDetails);
        var home = await guest.GetStringAsync("/");
        Assert.Contains("Bakery Catalogue", home);
        Assert.Contains("Lemon tart", home);
        Assert.Contains("Lemons, flour, eggs", home);
    }

    [Fact]
    public async Task CartIsPrivateAndCheckoutSavesOrder()
    {
        using var site = new TestSite();
        using var first = site.Start();
        using var guest = site.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        Assert.Equal(HttpStatusCode.Redirect, (await guest.GetAsync("/Cart")).StatusCode);

        await RegisterUser(first);
        int treatId;
        using (var scope = site.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<PierresContext>();
            var treat = new Treat { Type = "Chocolate cake", PriceCents = 650 };
            db.Treats.Add(treat);
            db.SaveChanges();
            treatId = treat.TreatId;
        }

        var token = await FormToken(first, $"/Treats/Details/{treatId}");
        var added = await first.PostAsync("/Cart/Add", Form(new()
        {
            ["treatId"] = treatId.ToString(),
            ["quantity"] = "2",
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, added.StatusCode);
        var cart = await first.GetStringAsync("/Cart");
        Assert.Contains("Chocolate cake", cart);
        Assert.Contains("$13.00", cart);

        using var second = site.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });
        await RegisterUser(second);
        Assert.Contains("Your cart is empty", await second.GetStringAsync("/Cart"));

        var checkoutToken = await FormToken(first, "/Cart");
        var checkout = await first.PostAsync("/Cart/Checkout", Form(new()
        {
            ["__RequestVerificationToken"] = checkoutToken
        }));
        Assert.Equal(HttpStatusCode.Redirect, checkout.StatusCode);
        Assert.Contains("/Cart/Confirmation/", checkout.Headers.Location?.ToString());
        var confirmationPath = checkout.Headers.Location!.ToString();
        var confirmation = await first.GetStringAsync(confirmationPath);
        Assert.Contains("No payment was collected", confirmation);
        Assert.Contains("Chocolate cake", confirmation);
        Assert.Contains("Your cart is empty", await first.GetStringAsync("/Cart"));
        Assert.Contains("Chocolate cake", await first.GetStringAsync("/Cart/Orders"));
        Assert.Equal(HttpStatusCode.NotFound, (await second.GetAsync(confirmationPath)).StatusCode);
        Assert.Contains("No orders yet", await second.GetStringAsync("/Cart/Orders"));

        using var checkScope = site.Services.CreateScope();
        var savedOrder = checkScope.ServiceProvider.GetRequiredService<PierresContext>().BakeryOrders.Single();
        Assert.Equal("Placed", savedOrder.Status);
        Assert.Equal(1300, savedOrder.TotalCents);
    }
    private static async Task RegisterUser(HttpClient client)
    {
        var token = await FormToken(client, "/Account/Register");
        var password = $"Aa!{Guid.NewGuid():N}";
        var response = await client.PostAsync("/Account/Register", Form(new()
        {
            ["Email"] = $"test-{Guid.NewGuid():N}@example.test",
            ["Password"] = password,
            ["ConfirmPassword"] = password,
            ["__RequestVerificationToken"] = token
        }));
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }

    private static async Task<string> FormToken(HttpClient client, string path)
    {
        var html = await client.GetStringAsync(path);
        var input = Regex.Match(html, "<input[^>]*name=\"__RequestVerificationToken\"[^>]*>");
        var value = Regex.Match(input.Value, "value=\"([^\"]+)\"");
        Assert.True(value.Success, "The form must render an antiforgery token.");
        return value.Groups[1].Value;
    }

    private static FormUrlEncodedContent Form(Dictionary<string, string> fields) => new(fields);
}

internal sealed class TestSite : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(Path.GetTempPath(), $"pierres-test-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = $"Data Source={_databasePath}"
            }));
    }

    public HttpClient Start()
    {
        var client = CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false,
            HandleCookies = true
        });
        using var scope = Services.CreateScope();
        scope.ServiceProvider.GetRequiredService<PierresContext>().Database.Migrate();
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing) return;
        SqliteConnection.ClearAllPools();
        foreach (var suffix in new[] { "", "-shm", "-wal" })
        {
            var path = _databasePath + suffix;
            if (File.Exists(path)) File.Delete(path);
        }
    }
}
