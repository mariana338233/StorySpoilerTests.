using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using System.Text.Json;

namespace StorySpoilerTests;

[TestFixture]
[NonParallelizable]
public class StoryTests
{
    private RestClient client = null!;
    private static string storyId = "";

    [OneTimeSetUp]
    public void Setup()
    {
        var baseUrl = "http://144.91.123.158:100/api";
        using var authClient = new RestClient(baseUrl);

        var request = new RestRequest(
            "User/Authentication", Method.Post);

        request.AddJsonBody(new
        {
            userName = Environment.GetEnvironmentVariable("STORY_USERNAME"),
            password = Environment.GetEnvironmentVariable("STORY_PASSWORD")
        });

        var response = authClient.Execute(request);

        Assert.That(response.IsSuccessful, Is.True);

        using var json = JsonDocument.Parse(response.Content!);

        var token = json.RootElement
            .GetProperty("accessToken").GetString();

        Assert.That(token, Is.Not.Null.And.Not.Empty);

        client = new RestClient(new RestClientOptions(baseUrl)
        {
            Authenticator = new JwtAuthenticator(token!)
        });
    }

    [OneTimeTearDown]
    public void Cleanup()
    {
        client?.Dispose();
    }
         [Test, Order(1)]
    public void CreateStory()
    {
        var request = new RestRequest("Story/Create", Method.Post);

        request.AddJsonBody(new StoryDTO
        {
            Title = "Test Story " + Guid.NewGuid(),
            Description = "This is an automated test story.",
            Url = ""
        });

        var response = client.Execute<ApiResponseDTO>(request);

        Assert.That((int)response.StatusCode, Is.EqualTo(201));
        Assert.That(response.Data, Is.Not.Null);
        Assert.That(response.Data!.StoryId, Is.Not.Null.And.Not.Empty);
        Assert.That(response.Data.Msg, Is.EqualTo("Successfully created!"));

        storyId = response.Data.StoryId!;
    }
    [Test, Order(2)]
public void EditStory()
{
    var request = new RestRequest(
        $"Story/Edit/{storyId}", Method.Put);

    request.AddJsonBody(new StoryDTO
    {
        Title = "Edited Story",
        Description = "Edited Description",
        Url = ""
    });

    var response = client.Execute<ApiResponseDTO>(request);

    Assert.That((int)response.StatusCode, Is.EqualTo(200));
    Assert.That(response.Data, Is.Not.Null);
    Assert.That(response.Data!.Msg, Is.EqualTo("Successfully edited"));
}
[Test, Order(3)]
public void GetAllStories()
{
    var request = new RestRequest(
        "Story/All", Method.Get);

    var response = client.Execute(request);

    Assert.That((int)response.StatusCode, Is.EqualTo(200));

    using var json = JsonDocument.Parse(response.Content!);

    Assert.That(json.RootElement.ValueKind, Is.EqualTo(JsonValueKind.Array));
    Assert.That(json.RootElement.GetArrayLength(), Is.GreaterThan(0));
}
[Test, Order(4)]
public void DeleteStory()
{
    var request = new RestRequest(
        $"Story/Delete/{storyId}", Method.Delete);

    var response = client.Execute<ApiResponseDTO>(request);

    Assert.That((int)response.StatusCode, Is.EqualTo(200));
    Assert.That(response.Data, Is.Not.Null);
    Assert.That(response.Data!.Msg, Is.EqualTo("Deleted successfully!"));
}
[Test, Order(5)]
public void CreateStoryWithoutRequiredFields()
{
    var request = new RestRequest(
        "Story/Create", Method.Post);

    request.AddJsonBody(new StoryDTO
    {
        Title = "",
        Description = "",
        Url = ""
    });

    var response = client.Execute(request);

    Assert.That((int)response.StatusCode, Is.EqualTo(400));
}
[Test, Order(6)]
public void EditNonExistingStory()
{
    var request = new RestRequest(
        $"Story/Edit/{Guid.NewGuid()}", Method.Put);

    request.AddJsonBody(new StoryDTO
    {
        Title = "Test Story",
        Description = "Test Description",
        Url = ""
    });

    var response = client.Execute<ApiResponseDTO>(request);

    Assert.That((int)response.StatusCode, Is.EqualTo(404));
    Assert.That(response.Data, Is.Not.Null);
    Assert.That(response.Data!.Msg, Does.Contain("No spoilers"));
}
[Test, Order(7)]
public void DeleteNonExistingStory()
{
    var request = new RestRequest(
        $"Story/Delete/{Guid.NewGuid()}", Method.Delete);

    var response = client.Execute<ApiResponseDTO>(request);

    Assert.That((int)response.StatusCode, Is.EqualTo(400));
    Assert.That(response.Data, Is.Not.Null);
    Assert.That(response.Data!.Msg,
        Is.EqualTo("Unable to delete this story spoiler!"));
}
    }
