using System.Net;

public class SmokeTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public SmokeTests(TestWebApplicationFactory factory)
    {
        factory.InitializeDatabase();
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetPlayers_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/players");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}