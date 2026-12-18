using GreaseMonkeyJournal.Api.Components.Models;
using GreaseMonkeyJournal.Components.Pages;
using GreaseMonkeyJournal.Api.Components.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.JSInterop;
using Moq;

namespace GreaseMonkeyJournal.Tests.Components;

public class VehicleIdentifierRenderingTests
{
    [Theory]
    [InlineData(typeof(Home), "S/N TEST-SERIAL", "N/A")]
    [InlineData(typeof(CreateReminder), "Fixture Mower (TEST-SERIAL)", "Fixture Unknown")]
    [InlineData(typeof(AllReminders), "Fixture Mower (TEST-SERIAL)", "Fixture Unknown")]
    public async Task ShowsTheIdentifierForEachVehicleType(Type page, string serialLabel, string missingLabel)
    {
        Vehicle[] fixtures =
        [
            new() { Id = 1, Make = "Fixture", Model = "Mower", VehicleType = VehicleType.Lawnmower, SerialNumber = "TEST-SERIAL" },
            new() { Id = 2, Make = "Fixture", Model = "Car", Registration = "TEST-PLATE" },
            new() { Id = 3, Make = "Fixture", Model = "Unknown", VehicleType = VehicleType.Implement }
        ];
        var vehicles = new Mock<IVehicleService>();
        vehicles.Setup(service => service.GetAllAsync()).ReturnsAsync(fixtures.ToList());
        var logs = new Mock<ILogEntryService>();
        logs.Setup(service => service.GetAllAsync()).ReturnsAsync(new List<LogEntry>());
        var reminders = new Mock<IReminderService>();
        reminders.Setup(service => service.GetAllRemindersWithVehicleAsync()).ReturnsAsync(fixtures
            .Select(vehicle => new Reminder { Id = vehicle.Id, Vehicle = vehicle, DueDate = DateTime.Today.AddDays(30) }).ToList());
        using var provider = new ServiceCollection().AddLogging()
            .AddSingleton(vehicles.Object).AddSingleton(logs.Object).AddSingleton(reminders.Object)
            .AddSingleton<NavigationManager>(new TestNavigationManager())
            .AddSingleton(Mock.Of<IJSRuntime>()).BuildServiceProvider();
        await using var renderer = new HtmlRenderer(provider, provider.GetRequiredService<ILoggerFactory>());
        var html = await renderer.Dispatcher.InvokeAsync(async () =>
            (await renderer.RenderComponentAsync(page, ParameterView.Empty)).ToHtmlString());

        Assert.Contains(serialLabel, html);
        Assert.Contains("TEST-PLATE", html);
        Assert.Contains(missingLabel, html);
        Assert.DoesNotContain("Fixture Mower ()", html);
        Assert.DoesNotContain("Fixture Unknown ()", html);
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager() => Initialize("https://example.invalid/", "https://example.invalid/");
    }
}
