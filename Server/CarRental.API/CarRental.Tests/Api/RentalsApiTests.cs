using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using CarRental.Application.Rentals;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CarRental.Tests.Api;

public class RentalsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly HttpClient _client;

    public RentalsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.WithWebHostBuilder(b =>
        {
            b.UseSetting("Pricing:BaseDailyRate", "500");
            b.UseSetting("Pricing:BaseKmPrice", "2");
        }).CreateClient();
    }

    private static object DeliveryBody(string booking, string category = "Combi") => new
    {
        bookingNumber = booking,
        registrationNumber = "ABC123",
        customerId = "19900101-1234",
        category,
        deliveredAt = "2026-12-01T10:00:00+01:00",
        odometerKm = 12000
    };

    [Fact]
    public async Task Full_flow_delivery_then_return_returns_price()
    {
        var booking = $"BK-{Guid.NewGuid():N}";

        var created = await _client.PostAsJsonAsync("/api/rentals/deliveries", DeliveryBody(booking));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.NotNull(created.Headers.Location);

        var returned = await _client.PostAsJsonAsync($"/api/rentals/{booking}/return", new
        {
            returnedAt = "2026-12-04T09:00:00+01:00",
            odometerKm = 12350
        });
        Assert.Equal(HttpStatusCode.OK, returned.StatusCode);

        var dto = await returned.Content.ReadFromJsonAsync<RentalDto>(Json);
        Assert.NotNull(dto);
        Assert.Equal(2650m, dto.Price);
        Assert.Equal(3, dto.NumberOfDays);
        Assert.Equal(350, dto.NumberOfKm);
    }

    [Fact]
    public async Task Swagger_document_describes_rental_endpoints()
    {
        var json = await _client.GetStringAsync("/swagger/v1/swagger.json");

        Assert.Contains("/api/rentals/deliveries", json);
        Assert.Contains("/api/rentals/{bookingNumber}/return", json);
        Assert.Contains("Registration of car delivery", json); // XML comment picked up
    }

    [Fact]
    public async Task Duplicate_booking_returns_409()
    {
        var booking = $"BK-{Guid.NewGuid():N}";
        await _client.PostAsJsonAsync("/api/rentals/deliveries", DeliveryBody(booking));

        var response = await _client.PostAsJsonAsync("/api/rentals/deliveries", DeliveryBody(booking));

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Missing_fields_return_400()
    {
        var response = await _client.PostAsJsonAsync("/api/rentals/deliveries", new { bookingNumber = "X" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Unknown_category_returns_400()
    {
        var response = await _client.PostAsJsonAsync("/api/rentals/deliveries", DeliveryBody("BK-X", "Spaceship"));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Return_of_unknown_booking_returns_404()
    {
        var response = await _client.PostAsJsonAsync("/api/rentals/does-not-exist/return", new
        {
            returnedAt = "2026-12-04T09:00:00+01:00",
            odometerKm = 12350
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Business_rule_violation_returns_422()
    {
        var booking = $"BK-{Guid.NewGuid():N}";
        await _client.PostAsJsonAsync("/api/rentals/deliveries", DeliveryBody(booking));

        var response = await _client.PostAsJsonAsync($"/api/rentals/{booking}/return", new
        {
            returnedAt = "2026-12-04T09:00:00+01:00",
            odometerKm = 100 // lower than at delivery
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }
}
