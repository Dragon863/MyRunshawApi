using FirebaseAdmin.Messaging;
using MyRunshaw.Application.Notifications;
using MyRunshaw.Domain.Entities;
using static MyRunshaw.Infrastructure.Notifications.FirebasePushService;
using Xunit;

namespace MyRunshaw.Workers.Tests;

public class NotificationTests
{
    [Fact]
    public async Task UpgradeReplacesTokenAndPreservesPreferences()
    {
        var repository = new Devices();
        var service = new NotificationDeviceService(repository);
        await service.RegisterDeviceAsync("TES12312312", "phone", new() { Token = "old" });
        var phone = Assert.Single(repository.Rows);
        Assert.Equal("old", phone.FcmToken);
        phone.BusNotificationsEnabled = false;
        await service.RegisterDeviceAsync("TES12312312", "phone", new() { Fid = "installation" });
        Assert.Same(phone, Assert.Single(repository.Rows));
        Assert.Null(phone.FcmToken);
        Assert.Equal("installation", phone.Fid);
        Assert.False(phone.BusNotificationsEnabled);

        await service.RegisterDeviceAsync("TES45645645", "phone", new() { Fid = "installation" });
        Assert.False(phone.IsActive);
        Assert.Null(phone.Fid);
        Assert.Equal("TES45645645", Assert.Single(repository.Rows, d => d.IsActive).StudentId);
    }

    [Fact]
    public void MulticastSeparatesLegacyTokensFromFidsAndKeepsResponseOrder()
    {
        var targets = Enumerable.Range(1, 501).Select(i => new PushTarget(i, $"fid-{i}", true))
            .Prepend(new PushTarget(0, "legacy", false));
        var batches = Batches(targets).ToArray();
        Assert.Equal(new[] { 1, 500, 1 }, batches.Select(b => b.Length));
        foreach (var batch in batches)
        {
            var message = new MulticastMessage();
            SetTargets(message, batch);
#pragma warning disable CS0618
            if (batch[0].IsFid)
            {
                Assert.Null(message.Tokens);
                Assert.Equal(batch.Select(t => t.Value), message.Fids);
            }
            else
            {
                Assert.Null(message.Fids);
                Assert.Equal("legacy", Assert.Single(message.Tokens));
            }
#pragma warning restore CS0618
        }
    }

    private sealed class Devices : INotificationDeviceRepository
    {
        public List<NotificationDevice> Rows { get; } = [];
        public Task<NotificationDevice?> GetDeviceAsync(string studentId, string deviceId) =>
            Task.FromResult(Rows.SingleOrDefault(d => d.StudentId == studentId && d.DeviceId == deviceId));
        public Task<NotificationDevice?> GetDeviceByTargetAsync(string? fid, string? token) =>
            Task.FromResult(Rows.SingleOrDefault(d => fid != null ? d.Fid == fid : d.FcmToken == token));
        public Task AddDeviceAsync(NotificationDevice device)
        {
            device.Id = Rows.Count + 1;
            Rows.Add(device);
            return Task.CompletedTask;
        }
        public Task UpdateDeviceAsync(NotificationDevice device) => Task.CompletedTask;
    }
}
