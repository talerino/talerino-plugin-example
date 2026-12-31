using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Ctrack.Plugins;
using Ctrack.Tests;
using Microsoft.AspNetCore.Mvc.Testing;
using Record = Ctrack.Plugins.Record;

namespace Talerino.Example.Tests;

public sealed class ExampleTests
{
    private static readonly DateOnly Today = new(2027, 1, 1);

    /// <summary>As its records could look after some use.</summary>
    private static readonly List<Record> Used =
    [
        Record.Of("thing", "a", new { name = "Breakfast", on = "2027-01-05", minor = 1250 }),
        Record.Of("thing", "b", new { name = "x", on = "2026-01-05" }),
    ];

    /// <summary>Every plugin has this test: every page, empty and used, for people who may and may not change something, with everything on it pressed.</summary>
    [Theory, InlineData("en"), InlineData("sl")]
    public async Task Its_pages_pass_what_every_plugin_has_to(string language)
    {
        foreach (var edit in new[] { true, false }) foreach (var records in new[] { Used, [] }) await PluginCheck.PagesAsync(new ExamplePlugin(), language, Today, edit, records);
    }

    /// <summary>The program around it, over HTTP as Talerino asks.</summary>
    [Fact]
    public async Task The_program_answers_and_says_nothing_about_what_went_wrong()
    {
        await using var program = new WebApplicationFactory<ExamplePlugin>();
        var client = program.CreateClient();
        Assert.Equal("example", (await client.GetFromJsonAsync<JsonElement>("/health")).GetProperty("plugin").GetString());
        var ask = new Ask("main", "en", Today, true, Used);
        async Task<Answer> AskAsync(Ask a)
        {
            var response = await client.PostAsJsonAsync("/v1/ask", a, Wire.Json);
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var answer = (await response.Content.ReadFromJsonAsync<Answer>(Wire.Json))!;
            Assert.Null(Check.Problem(Plugin.Find("example")!, a, answer));
            return answer;
        }
        Assert.Contains("Breakfast", JsonSerializer.Serialize((await AskAsync(ask)).Page, Wire.Json));
        Assert.NotNull((await AskAsync(ask with { Do = "delete", Values = new() { ["key"] = "a" } })).Delete);
        var wrong = await client.PostAsync("/v1/ask", new StringContent("""{"page":"main","secret":"Breakfast"}""", System.Text.Encoding.UTF8, "application/json"));
        Assert.False(wrong.IsSuccessStatusCode);
        Assert.DoesNotContain("Breakfast", await wrong.Content.ReadAsStringAsync());
    }
}
