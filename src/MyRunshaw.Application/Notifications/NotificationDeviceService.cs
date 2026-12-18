using MyRunshaw.Application.Notifications;
using MyRunshaw.Contracts.Requests;
using MyRunshaw.Contracts.Responses;
using MyRunshaw.Domain.Entities;

public class NotificationDeviceService : INotificationDeviceService
{
    private readonly INotificationDeviceRepository _repository;

    public NotificationDeviceService(INotificationDeviceRepository repository)
    {
        _repository = repository;
    }

    public async Task RegisterDeviceAsync(string studentId, string deviceId, RegisterNotificationDeviceRequest request)
    {
        var fid = string.IsNullOrWhiteSpace(request.Fid) ? null : request.Fid;
        var token = string.IsNullOrWhiteSpace(request.Token) ? null : request.Token;
        var existing = await _repository.GetDeviceAsync(studentId, deviceId);
        var previous = await _repository.GetDeviceByTargetAsync(fid, token);
        if (previous is not null && previous.Id != existing?.Id)
        {
            previous.Fid = null;
            previous.FcmToken = null;
            previous.IsActive = false;
            await _repository.UpdateDeviceAsync(previous);
        }

        // Upgrade the existing installation in place so its preferences survive.
        var device = existing ?? new NotificationDevice { StudentId = studentId, DeviceId = deviceId };
        device.Fid = fid;
        device.FcmToken = token;
        device.Name = request.Name;
        device.Platform = request.Platform;
        device.AppVersion = request.AppVersion;
        device.IsActive = true;
        device.LastSeenAt = DateTime.UtcNow;

        if (existing is null)
            await _repository.AddDeviceAsync(device);
        else
            await _repository.UpdateDeviceAsync(device);
    }

    public async Task<NotificationDevicePreferences?> GetPreferencesAsync(string studentId, string deviceId)
    {
        var device = await _repository.GetDeviceAsync(studentId, deviceId);
        if (device is null)
        {
            return null;
        }

        return new NotificationDevicePreferences
        {
            NotificationsEnabled = device.NotificationsEnabled,
            BusNotificationsEnabled = device.BusNotificationsEnabled
        };
    }

    public async Task UpdatePreferencesAsync(string studentId, string deviceId, UpdateNotificationDevicePreferencesRequest request)
    {
        var device = await _repository.GetDeviceAsync(studentId, deviceId)
            ?? throw new KeyNotFoundException("Notification device not found.");

        if (request.NotificationsEnabled.HasValue)
        {
            device.NotificationsEnabled = request.NotificationsEnabled.Value;
        }

        if (request.BusNotificationsEnabled.HasValue)
        {
            device.BusNotificationsEnabled = request.BusNotificationsEnabled.Value;
        }

        device.LastSeenAt = DateTime.UtcNow;
        await _repository.UpdateDeviceAsync(device);
    }
}
